using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }

    [Header("Movimento")]
    private float velocidade = 5f;
    [SerializeField] private float forcaSalto = 7f;

    [Header("Chão")]
    [SerializeField] private LayerMask camadaChao;
    [SerializeField] private float distanciaChao = 0.05f;

    private Rigidbody2D rb;
    private Collider2D colisor;
    private SpriteRenderer sr;
    private PlayerInputReader input;
    private Camera cam;

    private float metadeLargura;
    private bool noChao;
    public bool NoChao => noChao; //acrescentado para a camara saber quando precisa de subir com o salto do personagem
    private bool saltoPedido;

    //movimento por código (ex.: andar sozinho até às escadas); ignora o input
    private bool automatico;
    private float direcaoAutomatica;
    private float Horizontal => automatico ? direcaoAutomatica : input.Horizontal;


    //caixa agarrada (E premido)
    private Caixa caixa;
    public bool AgarrandoCaixa => caixa != null;


    //Animação
    [SerializeField] private Animator animator;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somMover, somSaltar;


    void Awake()
    {
        Instance = this;

        rb = GetComponent<Rigidbody2D>();
        colisor = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();
        input = GetComponent<PlayerInputReader>();
        animator = GetComponent<Animator>();
        cam = Camera.main;

        rb.freezeRotation = true; //para o boneco não tombar ao andar ou bater nas paredes
        colisor.sharedMaterial = new PhysicsMaterial2D("SemAtrito") { friction = 0f, bounciness = 0f };
    }

    void Start()
    {
        metadeLargura = sr.bounds.extents.x;
    }

    void OnDestroy()
    {
        if (Instance == this) 
            Instance = null;
    }

    void Update()
    {
        // larga a caixa quando o E é solto ou se afastar demasiado
        if (caixa != null)
        {
            float dist = Vector2.Distance(transform.position, caixa.transform.position);
            if (!input.InteragirSegurado || dist > caixa.DistanciaMaxima)
            {
                LargarCaixa();
            }
        }

        if (input.SaltoPressionado && noChao && caixa == null)
            saltoPedido = true;

        if (caixa != null)
        {
            float dist = Vector2.Distance(transform.position, caixa.transform.position);
            if (!input.InteragirSegurado || dist > caixa.DistanciaMaxima)
            {
                LargarCaixa();
            }
        }

        float h = Horizontal;

        if (h > 0f)
            sr.flipX = false;
        else if (h < 0f)
            sr.flipX = true;
    }

    void FixedUpdate()
    {
        noChao = EstaNoChao();
        float h = input.Horizontal;

        //passo 1: agarrado a uma caixa o jogador fica parado
        if (caixa != null)
            h = 0f;

        //impede o jogador de sair da vista da câmara
        if (cam != null)
        {
            float minX = cam.ViewportToWorldPoint(new Vector3(0f, 0f, cam.nearClipPlane)).x + metadeLargura;
            float maxX = cam.ViewportToWorldPoint(new Vector3(1f, 0f, cam.nearClipPlane)).x - metadeLargura;
            Vector2 pos = rb.position;

            if (pos.x <= minX && h < 0f) h = 0f;
            else if (pos.x >= maxX && h > 0f) h = 0f;

            if (pos.x < minX || pos.x > maxX)
                rb.position = new Vector2(Mathf.Clamp(pos.x, minX, maxX), pos.y);
        }

        bool agarrado = caixa != null;
        float velocidadeAtual = agarrado ? velocidade * caixa.FatorVelocidade : velocidade;

        if (agarrado)
        {
            // O jogador anda à velocidade reduzida e a caixa acompanha exatamente o mesmo deslocamento X
            float vx = h * velocidadeAtual;
            rb.linearVelocity = new Vector2(vx, rb.linearVelocity.y);
            caixa.MoverDeltaX(vx * Time.fixedDeltaTime);
        }
        else
            rb.linearVelocity = new Vector2(h * velocidadeAtual, rb.linearVelocity.y);
        
        if(h!=0)
        {
            TocarSom(somMover);
            animator.SetBool("isWalking", true);
        }
        else
            animator.SetBool("isWalking", false);

        if (saltoPedido)
        {
            saltoPedido = false;
            if (noChao) {
                TocarSom(somSaltar);
                animator.SetBool("isJumping", true);
                rb.AddForce(Vector2.up * forcaSalto, ForceMode2D.Impulse);
            }
        }
        else
            animator.SetBool("isJumping", false);
    }

    bool EstaNoChao()
    {
        Bounds b = colisor.bounds;
        Vector2 origem = new Vector2(b.center.x, b.min.y);
        Vector2 tamanho = new Vector2(b.size.x * 0.9f, distanciaChao);

        return Physics2D.BoxCast(origem, tamanho, 0f, Vector2.down, distanciaChao, camadaChao).collider != null;
    }

    //usado pelo CheckpointManager ao regressar a um checkpoint
    public void Teleportar(Vector2 destino)
    {
        caixa = null;
        transform.position = destino;
        rb.position = destino;
        rb.linearVelocity = Vector2.zero;
        saltoPedido = false;
    }

    //usado pelo GestorNiveis para o jogador andar sozinho (direção != 0)
    public void IniciarMovimentoAutomatico(float direcao)
    {
        automatico = true;
        direcaoAutomatica = Mathf.Sign(direcao);
    }

    public void PararMovimentoAutomatico()
    {
        automatico = false;
        direcaoAutomatica = 0f;
    }

    [SerializeField] private float forcaEmpurrao = 7f;

    private void OnCollisionStay2D(Collision2D collision)
    {
        bool eInimigo = collision.gameObject.CompareTag("Enemy") ||
                        collision.gameObject.GetComponentInParent<EnemyBase>() != null;

        if (!eInimigo)
            return;

        noStay(collision);
    }

    private void noStay(Collision2D collision)
    {
        if (rb == null)
            return;

        bool jogadorPorCima = false;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y < -0.25f)
            {
                jogadorPorCima = true;
                break;
            }
        }

        // Fallback caso a normal venha mais inclinada ou o contacto seja pelo topo
        if (!jogadorPorCima && transform.position.y > collision.transform.position.y + 0.15f)
        {
            jogadorPorCima = true;
        }

        if (jogadorPorCima)
        {
            float direcao = (transform.position.x >= collision.transform.position.x) ? 1f : -1f;
            rb.linearVelocity = new Vector2(direcao * forcaEmpurrao, rb.linearVelocity.y);
        }
    }


    //chamado pela Caixa quando o jogador carrega em E junto dela
    public void AgarrarCaixa(Caixa c)
    {
        caixa = c;
        caixa.Agarrar();
        saltoPedido = false;

        //fica virado para a caixa
        sr.flipX = c.transform.position.x < transform.position.x;
    }

    public void LargarCaixa()
    {
        if (caixa == null) 
            return;

        caixa.Largar();
        caixa = null;
    }

    private void TocarSom(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }

}
