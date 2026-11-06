using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public enum EstadoInimigo { Patrulha, Perseguicao, Ataque }
    public EstadoInimigo estadoAtual;

    [Header("Movimento & Patrulha")]
    public float velPatrulha = 2f;
    public float velPerseguicao = 4f;
    private Transform[] pontosPatrulha; 
    private int idxAtualPonto = 0;

    [Header("Deteção & Combate")]
    private Transform jogador; 
    public float raioDeteccao = 6f; 
    public float raioAtaque = 3f;    
    private EnemyAttack ataque; 

    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        ataque = GetComponent<EnemyAttack>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) 
            jogador = playerObj.transform;

        Debug.Log(estadoAtual);

        if (estadoAtual != EstadoInimigo.Perseguicao)
        {
            ConfigurarPatrulhaFixa();
            estadoAtual = EstadoInimigo.Patrulha;
        }
    }

    void ConfigurarPatrulhaFixa()
    {
        GameObject pontoA = new GameObject(gameObject.name + "_PontoA");
        GameObject pontoB = new GameObject(gameObject.name + "_PontoB");

        pontoA.transform.position = transform.position + Vector3.left * 3f;
        pontoB.transform.position = transform.position + Vector3.right * 3f;

        pontosPatrulha = new Transform[] { pontoA.transform, pontoB.transform };
    }

    void Update()
    {
        if (jogador == null) return;

        float distanciaAoJogador = Vector2.Distance(transform.position, jogador.position);

        switch (estadoAtual)
        {
            case EstadoInimigo.Patrulha:
                Patrulhar();
                if (distanciaAoJogador <= raioDeteccao)
                    estadoAtual = EstadoInimigo.Perseguicao;

                break;

            case EstadoInimigo.Perseguicao:
                Perseguir(); 
                
                if (distanciaAoJogador <= raioAtaque)
                    estadoAtual = EstadoInimigo.Ataque;
                else if (distanciaAoJogador > raioDeteccao * 1.5f)
                    estadoAtual = EstadoInimigo.Patrulha;

                break;

            case EstadoInimigo.Ataque:
                Perseguir();
                sr.flipX = jogador.position.x > transform.position.x? false : true;

                if (distanciaAoJogador > raioAtaque)
                    estadoAtual = EstadoInimigo.Perseguicao;

                break;
        }
    }

    void Patrulhar()
    {
        if (pontosPatrulha == null || pontosPatrulha.Length == 0) 
            return;

        Transform pontoDestino = pontosPatrulha[idxAtualPonto];
        transform.position = Vector2.MoveTowards(transform.position, pontoDestino.position, velPatrulha * Time.deltaTime);

        sr.flipX = (pontoDestino.position.x < transform.position.x);

        if (Vector2.Distance(transform.position, pontoDestino.position) < 0.2f)
            idxAtualPonto = (idxAtualPonto + 1) % pontosPatrulha.Length;
    }

    void Perseguir()
    {
        Vector2 destino = new Vector2(jogador.position.x, transform.position.y);
        transform.position = Vector2.MoveTowards(transform.position, destino, velPerseguicao * Time.deltaTime);

        sr.flipX = (jogador.position.x < transform.position.x);
    }
}