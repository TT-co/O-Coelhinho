using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CenaFinalController : MonoBehaviour
{
    [SerializeField] private RawImage[] imagensFinais;
    [SerializeField] private float duracaoFade = 1.2f;
    [SerializeField] private float tempoEntreImagens = 0.6f;


    [SerializeField] private GameObject painelCreditos;
    [SerializeField] private CreditosScroll creditosScroll;
    [SerializeField] private float duracaoCreditos = 7f;
    [SerializeField] private string nomeCenaMenu = "Menu Inicial";

    void Start()
    {
        if (painelCreditos != null)
            painelCreditos.SetActive(false);

        PrepararImagens();
        StartCoroutine(SequenciaFinal());
    }

    private void PrepararImagens()
    {
        if (imagensFinais == null)
            return;

        for (int i = 0; i < imagensFinais.Length; i++)
        {
            if (imagensFinais[i] == null)
                continue;

            Color cor = imagensFinais[i].color;
            cor.a = 0f;
            imagensFinais[i].color = cor;
            imagensFinais[i].gameObject.SetActive(true);
        }
    }

    private IEnumerator SequenciaFinal()
    {
        if (imagensFinais != null)
        {
            for (int i = 0; i < imagensFinais.Length; i++)
            {
                RawImage img = imagensFinais[i];
                if (img == null)
                    continue;

                yield return StartCoroutine(FadeInImagem(img, duracaoFade));

                if (tempoEntreImagens > 0f)
                    yield return new WaitForSeconds(tempoEntreImagens);
            }
        }

        if (painelCreditos != null)
        {
            painelCreditos.SetActive(true);

            CreditosScroll scroll = creditosScroll != null
                ? creditosScroll
                : painelCreditos.GetComponentInChildren<CreditosScroll>(true);

            if (scroll != null)
                scroll.IniciarScroll(duracaoCreditos);
        }

        if (duracaoCreditos > 0f)
            yield return new WaitForSeconds(duracaoCreditos);

        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        SceneManager.LoadScene(nomeCenaMenu);
    }

    private IEnumerator FadeInImagem(RawImage img, float duracao)
    {
        if (duracao <= 0f)
        {
            Color c = img.color;
            c.a = 1f;
            img.color = c;
            yield break;
        }

        float tempo = 0f;
        Color corInicial = img.color;
        corInicial.a = 0f;
        img.color = corInicial;

        while (tempo < duracao)
        {
            tempo += Time.deltaTime;
            float t = Mathf.Clamp01(tempo / duracao);
            Color corAtual = img.color;
            corAtual.a = t;
            img.color = corAtual;
            yield return null;
        }

        Color corFinal = img.color;
        corFinal.a = 1f;
        img.color = corFinal;
    }
}