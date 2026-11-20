using UnityEngine;
using System.Collections;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class CameraFollow : MonoBehaviour
{
    public Transform alvo; 
    public float suavizacao = 5f; 
    
    [Header("Chão do Corredor")]
    public SpriteRenderer chaoSpriteRenderer;

    private float posYInicial; 
    private Camera cam;
    private float metadeLarguraCamara;
    private float minXCorredor;
    private float maxXCorredor;

    //efeito falha energia
    private Vignette vignette;
    private Coroutine rotinaVignette;
    private int falhasAtivas;

    void Start()
    {
        posYInicial = transform.position.y;
        cam = GetComponent<Camera>();

        float alturaCamara = cam.orthographicSize;
        metadeLarguraCamara = alturaCamara * cam.aspect;

        //calcula automaticamente os limites com base no tamanho do chão e na posição dele
        if (chaoSpriteRenderer != null)
        {
            Bounds limitesChao = chaoSpriteRenderer.bounds;
            minXCorredor = limitesChao.min.x;
            maxXCorredor = limitesChao.max.x;
        }

        InicializarVignette();
    }

    void LateUpdate()
    {
        AtualizarVignette();
        
        if (alvo == null) return;

        Vector3 posicaoDesejada = new Vector3(alvo.position.x, posYInicial, -10f);

        //calcula os limites permitidos para a câmara não sair de cima do chão
        float minPermitido = minXCorredor + metadeLarguraCamara;
        float maxPermitido = maxXCorredor - metadeLarguraCamara;

        posicaoDesejada.x = Mathf.Clamp(posicaoDesejada.x, minPermitido, maxPermitido);

        Vector3 posicaoSuavizada = Vector3.Lerp(transform.position, posicaoDesejada, suavizacao * Time.deltaTime);
        transform.position = posicaoSuavizada;
    }

    void InicializarVignette()
    {
        var vol = FindAnyObjectByType<Volume>();
        if (vol && vol.profile) 
            vol.profile.TryGet(out vignette);
    }

    void AtualizarVignette()
    {
        if (vignette == null || falhasAtivas <= 0 || alvo == null) return;

        Vector3 vp = Camera.main.WorldToViewportPoint(alvo.position);
        vignette.center.Override(new Vector2(Mathf.Clamp01(vp.x), Mathf.Clamp01(vp.y)));
    }

    public void DefinirFalhaEnergia(bool semEnergia)
    {
        if (vignette == null) return;

        falhasAtivas = Mathf.Max(0, falhasAtivas + (semEnergia ? 1 : -1));
        bool ligarEfeito = falhasAtivas > 0;

        vignette.intensity.overrideState = true;
        vignette.smoothness.overrideState = true;
        vignette.center.overrideState = true;

        if (rotinaVignette != null) StopCoroutine(rotinaVignette);
        rotinaVignette = StartCoroutine(AnimarVignette(ligarEfeito ? 0.78f : 0f, ligarEfeito ? 0.65f : 0.2f));
    }

    IEnumerator AnimarVignette(float alvoInt, float alvoSmooth)
    {
        while (Mathf.Abs(vignette.intensity.value - alvoInt) > 0.01f)
        {
            vignette.intensity.value = Mathf.MoveTowards(vignette.intensity.value, alvoInt, 6f * Time.deltaTime);
            vignette.smoothness.value = Mathf.MoveTowards(vignette.smoothness.value, alvoSmooth, 6f * Time.deltaTime);
            yield return null;
        }
        vignette.intensity.value = alvoInt;
        vignette.smoothness.value = alvoSmooth;
    }
}