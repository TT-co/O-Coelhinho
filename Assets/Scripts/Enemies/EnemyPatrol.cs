using UnityEngine;

public class EnemyPatrol : EnemyBase
{
    public enum Estado { Patrulha, Perseguicao }

    [Header("Patrulha")]
    [SerializeField] private float distanciaPatrulha = 4f; //distância para a esquerda e direita a partir do centro
    [SerializeField] private float margemChegada = 0.2f;

    [Header("Deteção & Ataque")]
    [SerializeField] private float raioDeteccao = 6f;
    [SerializeField] private float raioAtaque = 6f;

    private Estado estadoAtual = Estado.Patrulha;
    private float centroPatrulhaX;
    private bool indoParaDireita = true;

    private float DestinoX => centroPatrulhaX + (indoParaDireita ? distanciaPatrulha : -distanciaPatrulha);

    protected override void Awake()
    {
        base.Awake();
        centroPatrulhaX = transform.position.x;
    }

    protected override void ComportamentoEspecifico()
    {
        float sqrDistancia = ((Vector2)jogador.position - rb.position).sqrMagnitude;

        switch (estadoAtual)
        {
            case Estado.Patrulha:
                Patrulhar();

                if (sqrDistancia <= raioDeteccao * raioDeteccao)
                    estadoAtual = Estado.Perseguicao;
                break;

            case Estado.Perseguicao:
                PerseguirEAtacar(sqrDistancia);

                float raioDesistir = raioDeteccao * 1.5f;

                if (sqrDistancia > raioDesistir * raioDesistir)
                {
                    estadoAtual = Estado.Patrulha;
                    centroPatrulhaX = rb.position.x; //recomeça a patrulha perto de onde ficou
                    ataque.PararAtaque();
                }
                
                break;
        }
    }

    void Patrulhar()
    {
        float destinoX = DestinoX;
        TocarSom(somMover);
        MoverHorizontalmenteAte(destinoX);
        VirarSpritePara(destinoX);

        if (Mathf.Abs(rb.position.x - destinoX) < margemChegada)
            indoParaDireita = !indoParaDireita;
    }

    void PerseguirEAtacar(float sqrDistancia)
    {
        MoverHorizontalmenteAte(jogador.position.x);
        VirarSpritePara(jogador.position.x);

        if (sqrDistancia <= raioAtaque * raioAtaque)
            ataque.TentarAtacar(jogador);
        else
            ataque.PararAtaque();
    }

    protected override void ResetarComportamento()
    {
        estadoAtual = Estado.Patrulha;
        indoParaDireita = true;
        centroPatrulhaX = PosicaoInicial.x;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, raioDeteccao);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, raioAtaque);
    }
}
