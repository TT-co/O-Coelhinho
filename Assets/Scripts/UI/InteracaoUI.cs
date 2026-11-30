using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Prompt [E] por cima do que se pode interagir e mensagens curtas de dica ("Está trancada...").
/// Cria-se sozinho na primeira utilização, com a sua própria UI feita por código (não precisa de estar na cena).
/// Quando tiveres arte, é só trocar a caixa do prompt por um sprite.
/// </summary>
/// 
/// ///<remarks>
/// Author: Claude AI
/// </remarks>
/// 
[DefaultExecutionOrder(100)] //corre depois da câmara, para o [E] não tremer
public class InteracaoUI : MonoBehaviour
{
    private static InteracaoUI instance;

    public static InteracaoUI Instance
    {
        get
        {
            if (instance == null)
                new GameObject("InteracaoUI").AddComponent<InteracaoUI>();

            return instance;
        }
    }

    private RectTransform canvasRect;
    private GameObject promptGO;
    private RectTransform prompt;
    private CanvasGroup painelDica;
    private Text textoDica;
    private Coroutine rotinaDica;

    private Vector3 posicaoPrompt;
    private bool promptPedido;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        Construir();
    }

    // ---------- API ----------

    //chamar em TODOS os frames enquanto o prompt deve aparecer; se deixar de ser chamado, desaparece sozinho
    public void MostrarPrompt(Vector3 posicaoMundo)
    {
        posicaoPrompt = posicaoMundo;
        promptPedido = true;
    }

    public void MostrarDica(string texto, float duracao = 3.5f)
    {
        if (string.IsNullOrEmpty(texto)) return;

        if (rotinaDica != null) StopCoroutine(rotinaDica);

        textoDica.text = texto;
        rotinaDica = StartCoroutine(DicaRotina(duracao));
    }

    // ---------- Funcionamento ----------

    void LateUpdate()
    {
        bool mostrar = promptPedido;
        promptPedido = false;

        Camera cam = Camera.main;
        if (!mostrar || cam == null)
        {
            if (promptGO.activeSelf) promptGO.SetActive(false);
            return;
        }

        Vector3 ecra = cam.WorldToScreenPoint(posicaoPrompt);
        if (ecra.z < 0f)
        {
            if (promptGO.activeSelf) promptGO.SetActive(false);
            return;
        }

        if (!promptGO.activeSelf) promptGO.SetActive(true);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, ecra, null, out Vector2 local);
        float flutuar = Mathf.Sin(Time.unscaledTime * 4f) * 4f; //pequeno movimento para chamar a atenção
        prompt.anchoredPosition = local + new Vector2(0f, flutuar);
    }

    IEnumerator DicaRotina(float duracao)
    {
        yield return FadeDica(1f, 0.15f);
        yield return new WaitForSecondsRealtime(duracao);
        yield return FadeDica(0f, 0.4f);
        rotinaDica = null;
    }

    IEnumerator FadeDica(float alvo, float duracao)
    {
        float inicio = painelDica.alpha;

        for (float t = 0f; t < duracao; t += Time.unscaledDeltaTime)
        {
            painelDica.alpha = Mathf.Lerp(inicio, alvo, t / duracao);
            yield return null;
        }

        painelDica.alpha = alvo;
    }

    // ---------- Construção da UI por código ----------

    void Construir()
    {
        Font fonte = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (fonte == null) fonte = Font.CreateDynamicFontFromOSFont("Arial", 24);

        GameObject canvasGO = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler));
        canvasGO.transform.SetParent(transform, false);

        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500; //abaixo do ecrã preto das transições

        CanvasScaler escala = canvasGO.GetComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1920f, 1080f);
        escala.matchWidthOrHeight = 0.5f;

        canvasRect = canvasGO.GetComponent<RectTransform>();

        //caixa [E]
        promptGO = new GameObject("PromptE", typeof(RectTransform), typeof(Image));
        promptGO.transform.SetParent(canvasGO.transform, false);

        prompt = promptGO.GetComponent<RectTransform>();
        prompt.anchorMin = new Vector2(0.5f, 0.5f);
        prompt.anchorMax = new Vector2(0.5f, 0.5f);
        prompt.pivot = new Vector2(0.5f, 0f);
        prompt.sizeDelta = new Vector2(52f, 52f);

        Image fundoPrompt = promptGO.GetComponent<Image>();
        fundoPrompt.color = new Color(0f, 0f, 0f, 0.75f);
        fundoPrompt.raycastTarget = false;

        Text letra = CriarTexto(promptGO.transform, "Letra", fonte, 32, FontStyle.Bold);
        letra.text = "E";
        Esticar(letra.rectTransform, 0f, 0f);

        promptGO.SetActive(false);

        //painel das dicas (em baixo ao centro)
        GameObject dicaGO = new GameObject("Dica", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        dicaGO.transform.SetParent(canvasGO.transform, false);

        RectTransform dicaRect = dicaGO.GetComponent<RectTransform>();
        dicaRect.anchorMin = new Vector2(0.5f, 0f);
        dicaRect.anchorMax = new Vector2(0.5f, 0f);
        dicaRect.pivot = new Vector2(0.5f, 0f);
        dicaRect.anchoredPosition = new Vector2(0f, 150f);
        dicaRect.sizeDelta = new Vector2(1000f, 76f);

        Image fundoDica = dicaGO.GetComponent<Image>();
        fundoDica.color = new Color(0f, 0f, 0f, 0.7f);
        fundoDica.raycastTarget = false;

        painelDica = dicaGO.GetComponent<CanvasGroup>();
        painelDica.alpha = 0f;
        painelDica.interactable = false;
        painelDica.blocksRaycasts = false;

        textoDica = CriarTexto(dicaGO.transform, "Texto", fonte, 28, FontStyle.Italic);
        Esticar(textoDica.rectTransform, 24f, 8f);
    }

    static Text CriarTexto(Transform pai, string nome, Font fonte, int tamanho, FontStyle estilo)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(pai, false);

        Text t = go.GetComponent<Text>();
        t.font = fonte;
        t.fontSize = tamanho;
        t.fontStyle = estilo;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;
        t.raycastTarget = false;
        return t;
    }

    static void Esticar(RectTransform rt, float horizontal, float vertical)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(horizontal, vertical);
        rt.offsetMax = new Vector2(-horizontal, -vertical);
    }
}