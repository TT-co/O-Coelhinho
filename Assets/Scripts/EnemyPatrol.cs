using UnityEngine;

public class EnemyPatrol : EnemyBase
{
    public enum Estado { Patrulha, Perseguicao }
    public Estado estadoAtual = Estado.Patrulha;

    [Header("Patrulha")]
    public float distanciaPatrulha = 6f; //distância para a esquerda e direita a partir do sítio onde nasce
    private Vector2 posicaoInicial;
    private Vector2 destinoAtual;
    private bool indoParaDireita = true;

    [Header("Deteção & Ataque")]
    public float raioDeteccao = 6f;
    public float raioAtaque = 6f;

    private Rigidbody2D rb;

    protected override void Start()
    {
        base.Start();

        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;

        posicaoInicial = transform.position;

        DefinirNovoDestino();

        estadoAtual = Estado.Patrulha;
    }

    void DefinirNovoDestino()
    {
        float posY = rb != null ? rb.position.y : transform.position.y;

        destinoAtual = indoParaDireita ? new Vector2(posicaoInicial.x + distanciaPatrulha, posY) : new Vector2(posicaoInicial.x - distanciaPatrulha, posY);
    }

    protected override void ComportamentoEspecifico()
    {
        if (jogador == null) 
            return;

        float distanciaAoJogador = Vector2.Distance(transform.position, jogador.position);

        switch (estadoAtual)
        {
            case Estado.Patrulha:
                Patrulhar();

                if (distanciaAoJogador <= raioDeteccao)
                    estadoAtual = Estado.Perseguicao;
                
                break;

            case Estado.Perseguicao:
                PerseguirEAtacar(distanciaAoJogador);

                if (distanciaAoJogador > raioDeteccao * 1.5f)
                {
                    estadoAtual = Estado.Patrulha;
                    posicaoInicial = transform.position; //atualiza a base para recomeçar a patrulha perto de onde ficou
                    DefinirNovoDestino();
                }
                break;
        }
    }

    void Patrulhar()
    {
        Vector2 posicaoAtual = rb != null ? rb.position : (Vector2)transform.position;
        Vector2 novaPosicao = Vector2.MoveTowards(posicaoAtual, destinoAtual, velocidade * Time.deltaTime);

        if (rb != null)
            rb.MovePosition(novaPosicao);
        else
            transform.position = novaPosicao;
       
        VirarSpritePara(destinoAtual);

        // Quando chega perto do destino, inverte a direção
        if (Vector2.Distance(transform.position, destinoAtual) < 0.2f)
        {
            indoParaDireita = !indoParaDireita;
            DefinirNovoDestino();
        }
    }

    void PerseguirEAtacar(float distanciaAoJogador)
    {
        Vector2 posicaoAtual = rb != null ? rb.position : (Vector2)transform.position;
        Vector2 destinoJogador = new Vector2(jogador.position.y, posicaoAtual.y); //mantém a altura estável
        destinoJogador = new Vector2(jogador.position.x, posicaoAtual.y);

        Vector2 novaPosicao = Vector2.MoveTowards(posicaoAtual, destinoJogador, velocidade * Time.deltaTime);

        if (rb != null)
            rb.MovePosition(novaPosicao);
        else
            transform.position = novaPosicao;
        
        VirarSpritePara(jogador.position);

        //se estiver dentro do raio de ataque, dispara as agulhas
        if (distanciaAoJogador <= raioAtaque)
        {
            if (ataque != null)
                ataque.TentarAtacar();
        }
    }
}