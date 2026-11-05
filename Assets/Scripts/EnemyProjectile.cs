using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    public float velocidade = 10f;
    public float raioDeteccao = 0.5f; //raio para detetar o jogador
    public LayerMask camadaJogador;
    //private Rigidbody2D rb;

    void Start()
    {
        /*rb = GetComponent<Rigidbody2D>();

        //faz a agulha disparar para a frente (ex: eixo X)
        rb.linearVelocity = transform.right * velocidade;*/
        
        //destrói a agulha ao fim de 3 segundos para não acumular lixo na memória
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        //move a agulha a direito na rotação em que foi criada
        transform.Translate(Vector3.right * velocidade * Time.deltaTime);

        //verifica a cada frame se passou perto do jogador ou da tesoura
        Collider2D hit = Physics2D.OverlapCircle(transform.position, raioDeteccao, camadaJogador);
        if (hit != null)
        {
            //se acertar no jogador
            PlayerHealth jogador = hit.GetComponent<PlayerHealth>();
            if (jogador != null)
            {
                jogador.TomarDano();
                Destroy(gameObject);
                return;
            }
        }
    }

    //desenha o raio de deteção no editor para ajustar se necessário
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, raioDeteccao);
    }

    /*private void OnTriggerEnter2D(Collider2D hitInfo)
    {
        //se acertar no jogador
        PlayerHealth jogador = hitInfo.GetComponent<PlayerHealth>();
        if (jogador != null)
        {
            jogador.TomarDano();
            Destroy(gameObject); //destrói a agulha ao embater
        }
        else if (hitInfo.CompareTag("Ground"))
        {
            Destroy(gameObject); //destrói se bater no chão
        }
    }*/
}