using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(PlayerInputReader))]
public class PlayerAttack : MonoBehaviour
{
    [Header("Ataque")]
    [SerializeField] private Transform pontoAtaque;
    [SerializeField] private float raioAtaque = 0.5f;
    
    //inimigos
    [SerializeField] private LayerMask camadaInimigo;
    [SerializeField] private float distanciaAtaqueHorizontal = 0.6f; //distância do centro do player até ao ponto de ataque
    [SerializeField] private int dano = 1;
    [SerializeField] private float tempoEntreAtaques = 0.3f;

    private SpriteRenderer sr;
    private PlayerInputReader input;
    private ContactFilter2D filtro;
    private readonly Collider2D[] alvos = new Collider2D[8]; //buffer reutilizado: não aloca memória por ataque
    private float proximoAtaque;

    [SerializeField] private Animator animator;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        input = GetComponent<PlayerInputReader>();
        animator = GetComponent<Animator>();

        filtro = new ContactFilter2D
        {
            useLayerMask = true,
            layerMask = camadaInimigo,
            useTriggers = true
        };

        if (pontoAtaque == null)
        {
            Debug.LogError("PlayerAttack: falta atribuir o pontoAtaque.", this);
            enabled = false;
        }
    }

    void Update()
    {
        AtualizarPosicaoPontoAtaque();

        //agarrado a uma caixa não ataca
        if (PlayerController.Instance != null && PlayerController.Instance.AgarrandoCaixa)
        {
            animator.SetBool("isAttacking", false);
            return;
        }

        if (input.AtaquePressionado && Time.time >= proximoAtaque)
            Atacar();
        else
            animator.SetBool("isAttacking", false);
    }

    void AtualizarPosicaoPontoAtaque()
    {
        float direcaoX = sr.flipX ? -distanciaAtaqueHorizontal : distanciaAtaqueHorizontal;

        pontoAtaque.localPosition = new Vector3(direcaoX, pontoAtaque.localPosition.y, 0f);
    }

    void Atacar()
    {
        // TO DO : GARANTIR QUE O ATAQUE FUNCIONA NUM ESTADO DE SALTO TAMBÉM
        animator.SetBool("isAttacking", true);
        proximoAtaque = Time.time + tempoEntreAtaques;
        //Debug.Log("ATACARRRR");

        int n = Physics2D.OverlapCircle(pontoAtaque.position, raioAtaque, filtro, alvos);

        for (int i = 0; i < n; i++)
        {
            //inimigos e agulhas implementam IDanificavel: cada um decide o que acontece ao levar dano
            if (alvos[i].TryGetComponent(out IDanificavel alvo))
                alvo.ReceberDano(dano);
        }

    }

    void OnDrawGizmosSelected()
    {
        if (pontoAtaque == null) 
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(pontoAtaque.position, raioAtaque);
    }
}
