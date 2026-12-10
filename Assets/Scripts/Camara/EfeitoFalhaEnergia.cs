using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/*
Falha de luz na fábrica: o vignette só aparece quando QUALQUER câmara de segurança está desligada,
e fica sempre centrado no jogador (como a câmara de jogo). Colocar na Main Camera.
Conta as câmaras desligadas em cada mudança (em vez de +1/-1), desta forma ele não desincroniza.
*/
public class EfeitoFalhaEnergia : MonoBehaviour
{
    [Header("Com falha de energia")]
    [SerializeField] private float intensidadeFalha = 0.78f;
    [SerializeField] private float suavidadeFalha = 0.65f;

    [Header("Normal (sem falha)")]
    [SerializeField] private float intensidadeNormal = 0f;
    [SerializeField] private float suavidadeNormal = 0.2f;

    [SerializeField] private float velocidadeTransicao = 6f;

    [SerializeField] private bool naZona = false;

    [Header("Centro do efeito")]
    [SerializeField] private Vector2 desvioAlvo = Vector2.zero;

    private Vignette vignette;
    private Camera cam;
    private SecurityCamera[] camaras;
    private Coroutine transicao;
    private bool efeitoAtivo;

    //efeito luzes e som
    private float duracaoFlashes = 1.0f;
    private int numeroFlashes = 3;
    private float picoFlashIntensidade = 0.35f;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somFalha;
    [SerializeField] private ParticleSystem[] faiscasTeto;


    void Start()
    {
        cam = GetComponent<Camera>();

        //procura o primeiro Volume que tenha mesmo um Vignette no perfil
        foreach (Volume v in FindObjectsByType<Volume>(FindObjectsSortMode.None))
        {
            if (v.profile != null && v.profile.TryGet(out vignette))
                break;
        }

        if (vignette == null)
        {
            Debug.LogWarning("EfeitoFalhaEnergia: não encontrei nenhum Volume com o override Vignette.", this);
            enabled = false;
            return;
        }

        vignette.active = true;
        vignette.intensity.overrideState = true;
        vignette.smoothness.overrideState = true;
        vignette.center.overrideState = true;

        //começa SEMPRE sem efeito, qualquer que seja o valor guardado no perfil do Volume
        vignette.intensity.value = intensidadeNormal;
        vignette.smoothness.value = suavidadeNormal;

        camaras = FindObjectsByType<SecurityCamera>(FindObjectsSortMode.None);
        foreach (SecurityCamera c in camaras)
            c.OnLigadaMudou += AoMudarCamara;

        //se alguma câmara já estiver desligada nesta altura, aplica logo
        AoMudarCamara(true);
    }

    //o centro segue o jogador enquanto o efeito estiver visível (inclui o desvanecer)
    void LateUpdate()
    {
        if (cam == null || PlayerController.Instance == null) 
            return;

        if (!efeitoAtivo && vignette.intensity.value <= 0.001f) 
            return;

        Vector3 posicaoAlvo = PlayerController.Instance.transform.position + (Vector3)desvioAlvo;
        Vector3 vp = cam.WorldToViewportPoint(posicaoAlvo);

        vignette.center.Override(new Vector2(Mathf.Clamp01(vp.x), Mathf.Clamp01(vp.y)));
    }

    void OnDestroy()
    {
        if (camaras == null) 
            return;

        foreach (SecurityCamera c in camaras)
            if (c != null) 
                c.OnLigadaMudou -= AoMudarCamara;
    }

    void AoMudarCamara(bool ligada)
    {
        bool algumaDesligada = false;

        if(naZona) {
            foreach (SecurityCamera c in camaras)
            {
                if (c != null && !c.estaLigada)
                {
                    algumaDesligada = true;
                    break;
                }
            }

            if (algumaDesligada == efeitoAtivo) 
                return;

            efeitoAtivo = algumaDesligada;

            if (transicao != null) 
                StopCoroutine(transicao);

            if (efeitoAtivo)
                transicao = StartCoroutine(SequenciaFalha());
            else
            {
                PararFaiscas();
                transicao = StartCoroutine(Animar(intensidadeNormal, suavidadeNormal));
            }

            transicao = StartCoroutine(Animar(efeitoAtivo ? intensidadeFalha : intensidadeNormal,
                efeitoAtivo ? suavidadeFalha : suavidadeNormal));
        }
    }

    public void ZonaInterior(bool dentro)
    {
        if (naZona == dentro)
            return;

        naZona = dentro;
    }

    IEnumerator Animar(float alvoIntensidade, float alvoSuavidade)
    {
        while (Mathf.Abs(vignette.intensity.value - alvoIntensidade) > 0.01f)
        {
            vignette.intensity.value = Mathf.MoveTowards(vignette.intensity.value, alvoIntensidade, velocidadeTransicao * Time.deltaTime);
            vignette.smoothness.value = Mathf.MoveTowards(vignette.smoothness.value, alvoSuavidade, velocidadeTransicao * Time.deltaTime);
            
            yield return null;
        }

        vignette.intensity.value = alvoIntensidade;
        vignette.smoothness.value = alvoSuavidade;
    }

    public void DesativarVignette()
    {
        vignette.active = false;
        return;
    }


    private IEnumerator SequenciaFalha()
    {
        if (audioSource != null && somFalha != null)
            audioSource.PlayOneShot(somFalha);

        TocarFaiscas();

        if (vignette != null && numeroFlashes > 0 && duracaoFlashes > 0f)
        {
            float passo = duracaoFlashes / (numeroFlashes * 2f);
            vignette.smoothness.value = Mathf.Max(suavidadeNormal, 0.45f);

            for (int i = 0; i < numeroFlashes; i++)
            {
                float t = 0f;
                while (t < passo)
                {
                    if (!efeitoAtivo)
                    {
                        PararFaiscas();
                        yield break;
                    }
                    t += Time.deltaTime;
                    vignette.intensity.value = Mathf.Lerp(intensidadeNormal, picoFlashIntensidade, t / passo);
                    yield return null;
                }

                t = 0f;
                while (t < passo)
                {
                    if (!efeitoAtivo)
                    {
                        PararFaiscas();
                        yield break;
                    }
                    t += Time.deltaTime;
                    vignette.intensity.value = Mathf.Lerp(picoFlashIntensidade, intensidadeNormal, t / passo);
                    yield return null;
                }
            }
        }

        PararFaiscas();
        yield return Animar(intensidadeFalha, suavidadeFalha);
    }

    private void TocarFaiscas()
    {
        if (faiscasTeto == null) 
            return;

        foreach (ParticleSystem ps in faiscasTeto)
        {
            if (ps != null)
                ps.Play();
        }
    }

    private void PararFaiscas()
    {
        if (faiscasTeto == null) 
            return;

        foreach (ParticleSystem ps in faiscasTeto)
        {
            if (ps != null)
                ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
}