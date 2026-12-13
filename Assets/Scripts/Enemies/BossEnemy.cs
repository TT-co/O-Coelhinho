using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossEnemy : EnemyBase
{
    public enum EstadoBoss { Patrulha, Perseguicao, TransicaoFase2, Morto }

    [Header("Patrulha")]
    [SerializeField] private float distanciaPatrulha = 4f;
    [SerializeField] private float margemChegada = 0.2f;

    [Header("Deteção & Ataque")]
    [SerializeField] private float raioDeteccao = 15f;
    [SerializeField] private float raioAtaque = 7f;
    [SerializeField] private float margemVirarX = 0.6f;

    [Header("Fase 2 e Transição")]
    [SerializeField] private int vidaFase2 = 6;
    [SerializeField] private float velocidadeFase2 = 2.6f;
    [SerializeField] private float duracaoPassosAtras = 0.7f;
    [SerializeField] private float velocidadePassosAtras = 1.8f;
    [SerializeField] private float duracaoEfeito = 1.5f;
    [SerializeField] private float folgaAposEfeito = 1.2f;
    [SerializeField] private string triggerEfeito = "effect";
    [SerializeField] private string boolSegundaFase = "segundaFase";
    [SerializeField] private string triggerMorte = "dead";

    [Header("Brilho na Transição")]
    [SerializeField] private Color corBrilho = new Color(1f, 0.9f, 0.5f, 1f);
    [SerializeField] private float intervaloBrilho = 0.18f;

    [Header("HUD de Vida")]
    [SerializeField] private VidaBossUI vidaVisual;

    [Header("Cena Final")]
    [SerializeField] private string nomeCenaFinal = "CenaFinal";
    [SerializeField] private float tempoAntesCenaFinal = 1.5f;

    private Animator anim;
    private EstadoBoss estadoAtual = EstadoBoss.Patrulha;
    private float centroPatrulhaX;
    private bool indoParaDireita = true;
    private bool fase2Ativada;
    private bool jaMorreu;
    private float velocidadeBase;
    private Color corOriginal;
    private Coroutine rotinaTransicao;

    private float DestinoX => centroPatrulhaX + (indoParaDireita ? distanciaPatrulha : -distanciaPatrulha);

    protected override void Awake()
    {
        base.Awake();
        anim = GetComponent<Animator>();
        centroPatrulhaX = transform.position.x;

        if (velocidade > 2.2f)
            velocidade = 2f;

        velocidadeBase = velocidade;

        if (sr != null)
            corOriginal = sr.color;

        int vidaMinimaBoss = Mathf.Max(vidaFase2 + 4, vidaFase2 + 1);
        if (VidaAtual < vidaMinimaBoss)
        {
            var campoVida = typeof(EnemyBase).GetField("vidaAtual", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (campoVida != null)
                campoVida.SetValue(this, vidaMinimaBoss);
        }

        if (vidaVisual == null)
            vidaVisual = GetComponentInChildren<VidaBossUI>(true);

        if (vidaVisual == null)
            vidaVisual = gameObject.AddComponent<VidaBossUI>();

        vidaVisual.Inicializar(VidaAtual);
    }

    public override void ReceberDano(int dano)
    {
        if (jaMorreu)
            return;

        base.ReceberDano(dano);
        vidaVisual?.AtualizarVida(VidaAtual);

        if (VidaAtual <= 0)
        {
            TratarMorteBoss();
            return;
        }

        if (!fase2Ativada && VidaAtual <= vidaFase2)
        {
            EntrarFase2();
        }
    }

    private void TratarMorteBoss()
    {
        if (jaMorreu)
            return;

        jaMorreu = true;
        estadoAtual = EstadoBoss.Morto;

        if (rotinaTransicao != null)
        {
            StopCoroutine(rotinaTransicao);
            rotinaTransicao = null;
        }

        if (sr != null)
            sr.color = corOriginal;

        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        ataque.PararAtaque();

        if (anim != null && !string.IsNullOrEmpty(triggerMorte))
        {
            anim.ResetTrigger(triggerMorte);
            anim.SetTrigger(triggerMorte);
        }

        if (!string.IsNullOrEmpty(nomeCenaFinal))
        {
            GameObject runnerObj = new GameObject("TransicaoCenaFinalBoss");
            DontDestroyOnLoad(runnerObj);
            TransicaoCenaFinalRunner runner = runnerObj.AddComponent<TransicaoCenaFinalRunner>();
            runner.Executar(nomeCenaFinal, tempoAntesCenaFinal);
        }
    }

    private void EntrarFase2()
    {
        if (jaMorreu)
            return;

        fase2Ativada = true;
        velocidade = velocidadeFase2;
        estadoAtual = EstadoBoss.TransicaoFase2;

        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        ataque.PararAtaque();

        if (rotinaTransicao != null)
            StopCoroutine(rotinaTransicao);

        rotinaTransicao = StartCoroutine(SequenciaTransicaoFase2());
    }

    private IEnumerator SequenciaTransicaoFase2()
    {
        bool aBrilhar = true;
        float proximoBrilho = Time.time;

        float direcaoRecuo = jogador != null
            ? (jogador.position.x >= rb.position.x ? -1f : 1f)
            : (indoParaDireita ? -1f : 1f);

        if (sr != null)
            sr.flipX = direcaoRecuo < 0f;

        float fimRecuo = Time.time + duracaoPassosAtras;
        while (Time.time < fimRecuo && !jaMorreu)
        {
            rb.linearVelocity = new Vector2(direcaoRecuo * velocidadePassosAtras, rb.linearVelocity.y);

            if (sr != null && Time.time >= proximoBrilho)
            {
                sr.color = aBrilhar ? corBrilho : corOriginal;
                aBrilhar = !aBrilhar;
                proximoBrilho = Time.time + intervaloBrilho;
            }

            yield return new WaitForFixedUpdate();
        }

        if (jaMorreu)
            yield break;

        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        if (anim != null)
        {
            if (!string.IsNullOrEmpty(boolSegundaFase))
                anim.SetBool(boolSegundaFase, true);

            if (!string.IsNullOrEmpty(triggerEfeito))
                anim.SetTrigger(triggerEfeito);
        }

        float fimEfeito = Time.time + duracaoEfeito;
        while (Time.time < fimEfeito && !jaMorreu)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

            if (sr != null && Time.time >= proximoBrilho)
            {
                sr.color = aBrilhar ? corBrilho : corOriginal;
                aBrilhar = !aBrilhar;
                proximoBrilho = Time.time + intervaloBrilho;
            }

            yield return null;
        }

        if (jaMorreu)
            yield break;

        if (sr != null)
            sr.color = corOriginal;

        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        ataque.PararAtaque();

        if (folgaAposEfeito > 0f)
            yield return new WaitForSeconds(folgaAposEfeito);

        if (jaMorreu)
            yield break;

        rotinaTransicao = null;
        estadoAtual = EstadoBoss.Perseguicao;
    }

    protected override void ComportamentoEspecifico()
    {
        if (jaMorreu || VidaAtual <= 0 || estadoAtual == EstadoBoss.Morto)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        if (estadoAtual == EstadoBoss.TransicaoFase2)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            ataque.PararAtaque();
            return;
        }

        float sqrDistancia = ((Vector2)jogador.position - rb.position).sqrMagnitude;

        switch (estadoAtual)
        {
            case EstadoBoss.Patrulha:
                Patrulhar();

                if (sqrDistancia <= raioDeteccao * raioDeteccao)
                    estadoAtual = EstadoBoss.Perseguicao;
                break;

            case EstadoBoss.Perseguicao:
                PerseguirEAtacar(sqrDistancia);

                float raioDesistir = raioDeteccao * 1.5f;
                if (!fase2Ativada && sqrDistancia > raioDesistir * raioDesistir)
                {
                    estadoAtual = EstadoBoss.Patrulha;
                    centroPatrulhaX = rb.position.x;
                    ataque.PararAtaque();
                }
                break;
        }
    }

    private void Patrulhar()
    {
        float destinoX = DestinoX;
        MoverHorizontalmenteAte(destinoX);
        VirarParaAlvoComMargem(destinoX);

        if (Mathf.Abs(rb.position.x - destinoX) < margemChegada)
            indoParaDireita = !indoParaDireita;
    }

    private void PerseguirEAtacar(float sqrDistancia)
    {
        MoverHorizontalmenteAte(jogador.position.x);
        VirarParaAlvoComMargem(jogador.position.x);

        if (sqrDistancia <= raioAtaque * raioAtaque)
            ataque.TentarAtacar(jogador);
        else
            ataque.PararAtaque();
    }

    private void VirarParaAlvoComMargem(float alvoX)
    {
        float dx = alvoX - rb.position.x;
        if (Mathf.Abs(dx) < margemVirarX)
            return;

        VirarSpritePara(alvoX);
    }

    protected override void ResetarComportamento()
    {
        if (rotinaTransicao != null)
        {
            StopCoroutine(rotinaTransicao);
            rotinaTransicao = null;
        }

        if (sr != null)
            sr.color = corOriginal;

        jaMorreu = false;
        fase2Ativada = false;
        velocidade = velocidadeBase;
        estadoAtual = EstadoBoss.Patrulha;
        indoParaDireita = true;
        centroPatrulhaX = PosicaoInicial.x;

        if (anim != null && !string.IsNullOrEmpty(boolSegundaFase))
            anim.SetBool(boolSegundaFase, false);

        int vidaMinimaBoss = Mathf.Max(vidaFase2 + 4, vidaFase2 + 1);
        var campoVida = typeof(EnemyBase).GetField("vidaAtual", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        if (campoVida != null && (int)campoVida.GetValue(this) < vidaMinimaBoss)
            campoVida.SetValue(this, vidaMinimaBoss);

        vidaVisual?.Inicializar(VidaAtual);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, raioDeteccao);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, raioAtaque);
    }

    private class TransicaoCenaFinalRunner : MonoBehaviour
    {
        public void Executar(string cena, float espera)
        {
            StartCoroutine(Rotina(cena, espera));
        }

        private IEnumerator Rotina(string cena, float espera)
        {
            if (espera > 0f)
                yield return new WaitForSecondsRealtime(espera);

            Time.timeScale = 1f;
            SceneManager.LoadScene(cena);
            Destroy(gameObject);
        }
    }
}