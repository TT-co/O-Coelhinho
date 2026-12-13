using System.Collections;
using UnityEngine;

public class CreditosScroll : MonoBehaviour
{
    [SerializeField] private RectTransform textoRect;
    [SerializeField] private RectTransform areaVisivel;
    [SerializeField] private float margemExtraFim = 40f;

    private Coroutine rotinaScroll;
    private Vector2 posInicial;

    void Awake()
    {
        if (textoRect != null)
            posInicial = textoRect.anchoredPosition;
    }

    public void IniciarScroll(float duracao)
    {
        if (textoRect == null || areaVisivel == null)
            return;

        if (rotinaScroll != null)
            StopCoroutine(rotinaScroll);

        rotinaScroll = StartCoroutine(ExecutarScroll(Mathf.Max(0.1f, duracao)));
    }

    private IEnumerator ExecutarScroll(float duracao)
    {
        Canvas.ForceUpdateCanvases();

        float alturaArea = areaVisivel.rect.height;
        float alturaTexto = textoRect.rect.height;

        // Começa em baixo (fora da área visível) e sobe até passar o topo
        float yInicial = -alturaArea * 0.5f - alturaTexto * 0.5f;
        float yFinal = alturaArea * 0.5f + alturaTexto * 0.5f + margemExtraFim;

        float xFixo = textoRect.anchoredPosition.x;
        textoRect.anchoredPosition = new Vector2(xFixo, yInicial);

        float decorrido = 0f;
        while (decorrido < duracao)
        {
            decorrido += Time.deltaTime;
            float t = Mathf.Clamp01(decorrido / duracao);
            float yAtual = Mathf.Lerp(yInicial, yFinal, t);
            textoRect.anchoredPosition = new Vector2(xFixo, yAtual);
            yield return null;
        }

        textoRect.anchoredPosition = new Vector2(xFixo, yFinal);
        rotinaScroll = null;
    }

    void OnDisable()
    {
        if (rotinaScroll != null)
        {
            StopCoroutine(rotinaScroll);
            rotinaScroll = null;
        }

        if (textoRect != null)
            textoRect.anchoredPosition = posInicial;
    }
}