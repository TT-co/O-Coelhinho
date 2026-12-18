using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VidaBossUI : MonoBehaviour
{
    [SerializeField] private Transform alvoBoss;
    [SerializeField] private Vector3 offsetTopo = new Vector3(0f, 1.8f, 0f);
    [SerializeField] private Sprite spriteCoracao;
    [SerializeField] private Color corCoracaoCheio = new Color(0.95f, 0.2f, 0.3f, 1f);
    [SerializeField] private Color corCoracaoVazio = new Color(0.25f, 0.22f, 0.28f, 0.55f);
    [SerializeField] private bool destacarCorFase2 = false;
    [SerializeField] private Color corCoracaoCheioFase2 = new Color(0.85f, 0.15f, 0.55f, 1f);
    [SerializeField] private float tamanhoCoracao = 28f;
    [SerializeField] private float espacamento = 6f;
    [SerializeField] private float escalaCanvas = 0.015f;
    [SerializeField] private bool esconderAoMorrer = true;

    private readonly List<Image> coracoes = new List<Image>();
    private RectTransform raizVisual;
    private Sprite spriteGerado;
    private int vidaMaxima;
    private int faseAtual = 1;

    void Awake()
    {
        if (alvoBoss == null)
            alvoBoss = transform.parent != null ? transform.parent : transform;

        if (spriteCoracao == null)
            spriteCoracao = ObterOuCriarSpriteCoracao();

        ConstruirEstruturaUI();
    }

    void LateUpdate()
    {
        if (alvoBoss == null || raizVisual == null)
            return;

        raizVisual.position = alvoBoss.position + offsetTopo;
        raizVisual.rotation = Quaternion.identity;
        raizVisual.localScale = Vector3.one * escalaCanvas;
    }

    public void Inicializar(int vidaInicial)
    {
        faseAtual = 1;
        vidaMaxima = Mathf.Max(1, vidaInicial);
        RecriarCoracoes(vidaMaxima);
        AtualizarVida(vidaMaxima);
    }

    // Chamado pelo BossEnemy para mostrar apenas os corações da fase atual
    public void ConfigurarFase(int fase, int vidaNaFase, int maxNaFase)
    {
        faseAtual = Mathf.Max(1, fase);
        int novoMax = Mathf.Max(1, maxNaFase);

        if (vidaMaxima != novoMax || coracoes.Count != novoMax)
        {
            vidaMaxima = novoMax;
            RecriarCoracoes(vidaMaxima);
        }

        AtualizarVida(vidaNaFase);
    }

    public void AtualizarVida(int vidaAtual)
    {
        int vidaClamped = Mathf.Clamp(vidaAtual, 0, vidaMaxima > 0 ? vidaMaxima : vidaAtual);

        if (coracoes.Count == 0 && vidaClamped > 0)
        {
            vidaMaxima = vidaClamped;
            RecriarCoracoes(vidaMaxima);
        }

        if (raizVisual != null)
        {
            if (esconderAoMorrer && vidaClamped <= 0)
            {
                raizVisual.gameObject.SetActive(false);
                return;
            }

            raizVisual.gameObject.SetActive(true);
        }

        Color corCheiaAtual = (destacarCorFase2 && faseAtual >= 2) ? corCoracaoCheioFase2 : corCoracaoCheio;

        for (int i = 0; i < coracoes.Count; i++)
        {
            Image img = coracoes[i];
            if (img == null)
                continue;

            img.color = i < vidaClamped ? corCheiaAtual : corCoracaoVazio;
        }
    }

    private void ConstruirEstruturaUI()
    {
        GameObject hudObj = new GameObject("HUD_Vida_Boss_Auto");
        raizVisual = hudObj.AddComponent<RectTransform>();
        raizVisual.position = (alvoBoss != null ? alvoBoss.position : transform.position) + offsetTopo;
        raizVisual.localScale = Vector3.one * escalaCanvas;

        Canvas canvas = hudObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 100;

        HorizontalLayoutGroup layout = hudObj.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = espacamento;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        ContentSizeFitter fitter = hudObj.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
    }

    private void RecriarCoracoes(int quantidade)
    {
        for (int i = coracoes.Count - 1; i >= 0; i--)
        {
            if (coracoes[i] != null)
                Destroy(coracoes[i].gameObject);
        }
        coracoes.Clear();

        if (raizVisual == null)
            return;

        for (int i = 0; i < quantidade; i++)
        {
            GameObject go = new GameObject($"Coracao_{i + 1}");
            go.transform.SetParent(raizVisual, false);

            RectTransform rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(tamanhoCoracao, tamanhoCoracao);

            Image img = go.AddComponent<Image>();
            img.sprite = spriteCoracao;
            img.color = corCoracaoCheio;
            img.raycastTarget = false;

            coracoes.Add(img);
        }
    }

    private Sprite ObterOuCriarSpriteCoracao()
    {
        if (spriteGerado != null)
            return spriteGerado;

        const int tamanho = 16;
        Texture2D tex = new Texture2D(tamanho, tamanho, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;

        for (int y = 0; y < tamanho; y++)
        {
            for (int x = 0; x < tamanho; x++)
            {
                float nx = (x - 7.5f) / 6.5f;
                float ny = (y - 6.5f) / 6.5f;
                float a = nx * nx + ny * ny - 1f;
                bool dentro = (a * a * a - nx * nx * ny * ny * ny) <= 0.05f;
                tex.SetPixel(x, y, dentro ? Color.white : Color.clear);
            }
        }

        tex.Apply();
        spriteGerado = Sprite.Create(tex, new Rect(0, 0, tamanho, tamanho), new Vector2(0.5f, 0.5f), 16f);
        return spriteGerado;
    }

    void OnDestroy()
    {
        if (raizVisual != null)
            Destroy(raizVisual.gameObject);
    }
}