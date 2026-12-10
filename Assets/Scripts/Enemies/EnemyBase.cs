using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(EnemyAttack))]
public abstract class EnemyBase : MonoBehaviour, IDanificavel, IResetavel
{
    [Header("Configuração Base")]
    [SerializeField] protected float velocidade = 3f;
    [SerializeField] private int vidaMaxima = 1;
    
    // TO DO: ponderar se mantemos isto ou não -> se marcado, um inimigo morto volta a aparecer quando o jogador regressa a um checkpoint
    [SerializeField] private bool respawnCheckpoint = true;

    protected Transform jogador;
    protected SpriteRenderer sr;
    protected Rigidbody2D rb;
    protected EnemyAttack ataque;

    protected Vector2 PosicaoInicial { get; private set; }
    private Animator animator;

    private int vidaAtual;
    private bool invocado; //nasceu de um alarme/objeto: é destruído ao voltar ao checkpoint

    protected virtual void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        ataque = GetComponent<EnemyAttack>();
        animator = GetComponent<Animator>();

        rb.freezeRotation = true;
        vidaAtual = vidaMaxima;
        PosicaoInicial = transform.position;

        RegistoResetaveis.Registar(this);
    }

    protected virtual void Start()
    {
        if (PlayerController.Instance != null)
            jogador = PlayerController.Instance.transform;
    }

    void OnDestroy()
    {
        RegistoResetaveis.Remover(this);
    }

    void FixedUpdate()
    {
        if (jogador == null) 
            return;

        ComportamentoEspecifico();
    }

    //cada classe filha implementa o seu comportamento (Patrulha vs Perseguição vs Boss)
    protected abstract void ComportamentoEspecifico();

    //repõe o que for específico da subclasse (estado, centro de patrulha...)
    protected virtual void ResetarComportamento() { }

    public void MarcarComoInvocado()
    {
        invocado = true;
    }

    public virtual void ReceberDano(int dano)
    {
        vidaAtual -= dano;

        if (vidaAtual <= 0)
            Morrer();
    }

    protected virtual void Morrer()
    {
        animator.SetTrigger("dead");
        if (invocado || !respawnCheckpoint) {
            animator.SetTrigger("dead");
        }
        else
            gameObject.SetActive(false); //fica desativado e volta no próximo reset
    }

    public void ResetarEstado()
    {
        if (invocado)
        {
            Destroy(gameObject);
            return;
        }

        gameObject.SetActive(true);
        vidaAtual = vidaMaxima;

        transform.position = PosicaoInicial;
        rb.position = PosicaoInicial;
        rb.linearVelocity = Vector2.zero;

        ataque.PararAtaque();
        ResetarComportamento();
    }

    protected void MoverHorizontalmenteAte(float alvoX)
    {
        float dx = alvoX - rb.position.x;
        float vx = Mathf.Clamp(dx / Time.fixedDeltaTime, -velocidade, velocidade);
        rb.linearVelocity = new Vector2(vx, rb.linearVelocity.y);
    }

    protected void VirarSpritePara(float alvoX)
    {
        float dx = alvoX - rb.position.x;

        if (dx > 0.01f) 
            sr.flipX = false;
        else if (dx < -0.01f) 
            sr.flipX = true;
    }
}
