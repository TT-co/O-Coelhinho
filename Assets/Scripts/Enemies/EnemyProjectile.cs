using UnityEngine;
using UnityEngine.Pool;

/*
Agulha disparada pelos inimigos. Usa pooling (via PoolProjeteis) em vez de Instantiate/Destroy
e deteta o impacto por trigger em vez de um OverlapCircle em cada frame.
O prefab precisa de Rigidbody2D + Collider2D (o script força Kinematic, sem gravidade e trigger).
*/
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class EnemyProjectile : MonoBehaviour, IDanificavel, IResetavel
{
    [SerializeField] private int dano = 1;
    [SerializeField] private float tempoDeVida = 3f;
    [SerializeField] private LayerMask camadaObstaculos;

    private Rigidbody2D rb;
    private ObjectPool<EnemyProjectile> pool;
    private Transform atirador;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnEnable()
    {
        RegistoResetaveis.Registar(this);
        Invoke(nameof(Devolver), tempoDeVida);
    }

    void OnDisable()
    {
        RegistoResetaveis.Remover(this);
        CancelInvoke();
    }

    public void DefinirPool(ObjectPool<EnemyProjectile> poolOrigem)
    {
        pool = poolOrigem;
    }

    public void Lancar(Transform quemDisparou, Vector2 posicao, Vector2 direcao, float velocidade)
    {
        atirador = quemDisparou;

        float angulo = Mathf.Atan2(direcao.y, direcao.x) * Mathf.Rad2Deg;
        transform.SetPositionAndRotation(posicao, Quaternion.Euler(0f, 0f, angulo));
        rb.linearVelocity = direcao * velocidade;
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        Debug.Log(outro);
        //a agulha nasce dentro do collider de quem a disparou: ignorar
        if (atirador != null && outro.transform.IsChildOf(atirador)) 
            return;

        PlayerHealth jogador = outro.GetComponentInParent<PlayerHealth>();

        if (jogador != null)
        {
            Debug.Log("TESTE");
            jogador.ReceberDano(dano);
            Devolver();
            return;
        }

        if ((camadaObstaculos.value & (1 << outro.gameObject.layer)) != 0)
            Devolver();
    }

    //o ataque do jogador destrói a agulha
    public void ReceberDano(int valor)
    {
        Debug.Log("destruir agulha");
        Devolver();
    }

    public void ResetarEstado()
    {
        Devolver();
    }

    public void Devolver()
    {
        if (!gameObject.activeSelf) 
            return;

        if (pool != null) 
            pool.Release(this);
        else 
            Destroy(gameObject);
    }
}
