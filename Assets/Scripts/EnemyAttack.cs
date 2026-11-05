using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public GameObject prefabAgulha; 
    public Transform pontoAtaque;  
    public float tempoEntreDisparos = 2f; //de quantos em quantos segundos atira
    private float contadorTempo;

    private Transform jogador;
    private Collider2D colisorProprio;


    void Start()
    {
        colisorProprio = GetComponent<Collider2D>();

        //procura automaticamente pelo jogador na cena através da Tag "Player"
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            jogador = player.transform;
        }
    }

    void Update()
    {
        if (jogador == null) return;

        contadorTempo += Time.deltaTime;

        //se o tempo passou, dispara uma agulha
        if (contadorTempo >= tempoEntreDisparos)
        {
            Disparar();
            contadorTempo = 0f;
        }
    }

    void Disparar()
    {
        if (prefabAgulha != null && pontoAtaque != null && jogador != null)
        {
            //1. calcula a direção exata do inimigo até ao jogador
            Vector2 direcao = (jogador.position - pontoAtaque.position).normalized;

            //2. calcula o ângulo em graus para onde a agulha deve apontar
            float angulo = Mathf.Atan2(direcao.y, direcao.x) * Mathf.Rad2Deg;
            Quaternion rotacaoDisparo = Quaternion.Euler(0f, 0f, angulo);

            //3. cria a agulha já virada e a apontar para o jogador
            GameObject novaAgulha = Instantiate(prefabAgulha, pontoAtaque.position, rotacaoDisparo);

            //ignora a colisão entre a agulha e a si próprio
            Collider2D colisorAgulha = novaAgulha.GetComponent<Collider2D>();
            if (colisorAgulha != null && colisorProprio != null)
            {
                Physics2D.IgnoreCollision(colisorAgulha, colisorProprio);
            }

            //4. aplica a velocidade na direção calculada
            Rigidbody2D rbAgulha = novaAgulha.GetComponent<Rigidbody2D>();
            if (rbAgulha != null)
            {
                rbAgulha.linearVelocity = direcao * 10f; 
            }
        }
    }

}
