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
    [SerializeField] private float forcaSalto = 5f;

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
    private bool saltoPedido;

    //movimento por código (ex.: andar sozinho até às escadas); ignora o input
    private bool automatico;
    private float direcaoAutomatica;
    private float Horizontal => automatico ? direcaoAutomatica : input.Horizontal;

    //Animação
    [SerializeField] private Animator animator;



    void Awake()
    {
        Instance = this;

        rb = GetComponent<Rigidbody2D>();
        colisor = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();
        input = GetComponent<PlayerInputReader>();
        cam = Camera.main;

        rb.freezeRotation = true; //para o boneco não tombar ao andar ou bater nas paredes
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
        if (input.SaltoPressionado && noChao)
            saltoPedido = true;

        float h = input.Horizontal;
        
        if (h > 0f) 
            sr.flipX = false;
        else if (h < 0f) 
            sr.flipX = true;
    }

    void FixedUpdate()
    {
        noChao = EstaNoChao();
        float h = input.Horizontal;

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

        if(h != 0) 
            animator.SetBool("isWalking", true);
        else
            animator.SetBool("isWalking", false);

        rb.linearVelocity = new Vector2(h * velocidade, rb.linearVelocity.y);

        if (saltoPedido)
        {
            saltoPedido = false;
            if (noChao) {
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
}
