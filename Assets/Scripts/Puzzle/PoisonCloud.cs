using UnityEngine;

[RequireComponent(typeof(PolygonCollider2D))]
public class PoisonCloud : MonoBehaviour, IResetavel
{
    [Header("Dano Contínuo")]
    [SerializeField] private int danoPorCiclo = 1;
    [SerializeField] private float intervaloSegundos = 2f;
    [SerializeField] private bool danoImediatoAoEntrar = false;

    private float proximoDanoTempo;
    private bool desativada;
    private PlayerHealth jogador;

    void Awake()
    {
        GetComponent<PolygonCollider2D>().isTrigger = true;
        RegistoResetaveis.Registar(this);
    }

    void Start()
    {
        SubscreverJogador();
    }

    void OnDestroy()
    {
        DessubscreverJogador();
        RegistoResetaveis.Remover(this);
    }

    void OnEnable()
    {
        desativada = false;
        proximoDanoTempo = Time.time + intervaloSegundos;
        SubscreverJogador();
    }

    private void SubscreverJogador()
    {
        PlayerHealth alvo = PlayerController.Instance != null
            ? PlayerController.Instance.GetComponent<PlayerHealth>()
            : FindFirstObjectByType<PlayerHealth>();

        if (alvo == null || alvo == jogador)
            return;

        DessubscreverJogador();
        jogador = alvo;
        jogador.OnPelucheMorreu += DesativarNuvem;
    }

    private void DessubscreverJogador()
    {
        if (jogador != null)
        {
            jogador.OnPelucheMorreu -= DesativarNuvem;
            jogador = null;
        }
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (desativada)
            return;

        PlayerHealth player = outro.GetComponentInParent<PlayerHealth>();
        if (player == null)
            return;

        if (player.CoracoesAtuais <= 0)
        {
            DesativarNuvem();
            return;
        }

        if (danoImediatoAoEntrar)
        {
            player.ReceberDano(danoPorCiclo);
            proximoDanoTempo = Time.time + intervaloSegundos;

            if (player.CoracoesAtuais <= 0)
                DesativarNuvem();
        }
        else
        {
            proximoDanoTempo = Time.time + intervaloSegundos;
        }
    }

    void OnTriggerStay2D(Collider2D outro)
    {
        if (desativada)
            return;

        PlayerHealth player = outro.GetComponentInParent<PlayerHealth>();
        if (player == null)
            return;

        if (player.CoracoesAtuais <= 0)
        {
            DesativarNuvem();
            return;
        }

        if (Time.time < proximoDanoTempo)
            return;

        player.ReceberDano(danoPorCiclo);
        proximoDanoTempo = Time.time + intervaloSegundos;

        if (player.CoracoesAtuais <= 0)
            DesativarNuvem();
    }

    public void DesativarNuvem()
    {
        if (desativada)
            return;

        desativada = true;
        GameObject alvo = gameObject;
        alvo.SetActive(false);
    }

    public void ResetarEstado()
    {
        return;
    }
}