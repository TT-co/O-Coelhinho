using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Prompt [E] por cima do que se pode interagir e mensagens curtas de dica ("Está trancada...").
/// Cria-se sozinho na primeira utilização, com a sua própria UI feita por código (não precisa de estar na cena).
/// Estilo: paleta Nyx8 (a mesma da MaquinaPonto), arestas vivas, contorno escuro grosso e relevo simples,
/// para condizer com o cenário. Quando tiveres arte final, é só trocar as caixas por sprites.
/// </summary>
/// 
/// ///<remarks>
/// Author: Claude AI
/// </remarks>
/// 
[DefaultExecutionOrder(100)] //corre depois da câmara, para o [E] não tremer
public class InteracaoUI : MonoBehaviour
{
    // ---------- Paleta Nyx8 ----------
    static readonly Color Preto = Cor("08141E");        //contornos e sombras
    static readonly Color AzulEscuro = Cor("0F2A3F");   //fundo das mensagens
    static readonly Color Creme = Cor("F6D6BD");        //texto e luz
    static readonly Color Areia = Cor("C3A38A");        //relevo da tecla
    static readonly Color MalvaEscuro = Cor("816271");  //moldura interior

    // ---------- Ajustes da mensagem ----------
    const bool DicaNoTopo = false;          //false = em baixo, ao centro
    const float DistanciaDaBorda = 70f;    //distância da mensagem ao topo (ou ao fundo) do ecrã
    const float OpacidadeFundo = 0.72f;    //0 = invisível, 1 = opaco
    const float OpacidadeContorno = 0.9f;
    const float LarguraMinima = 320f;
    const float LarguraMaxima = 900f;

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
    private RectTransform dicaRect;
    private CanvasGroup painelDica;
    [SerializeField] private Text textoDica;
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
        AjustarTamanhoDica(texto);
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

        //flutua aos "saltinhos" de 2 unidades (estilo pixel art) e fica sempre em posições inteiras
        float flutuar = Mathf.Round(Mathf.Sin(Time.unscaledTime * 4f) * 3f) * 2f;
        prompt.anchoredPosition = new Vector2(Mathf.Round(local.x), Mathf.Round(local.y + flutuar));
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
            AplicarAlphaDica(Mathf.Lerp(inicio, alvo, t / duracao));
            yield return null;
        }

        AplicarAlphaDica(alvo);
    }

    //a mensagem desliza um pouco ao aparecer e ao desaparecer
    void AplicarAlphaDica(float alpha)
    {
        painelDica.alpha = alpha;

        float deslize = (1f - alpha) * 16f;
        float y = DicaNoTopo ? -DistanciaDaBorda + deslize : DistanciaDaBorda - deslize;
        dicaRect.anchoredPosition = new Vector2(0f, Mathf.Round(y));
    }

    //a caixa acompanha o tamanho do texto (curto = caixa pequena; comprido = mais linhas)
    void AjustarTamanhoDica(string texto)
    {
        const float margemX = 80f;   //contorno + moldura + espaço, dos dois lados
        const float margemY = 40f;
        const float alturaLinha = 34f;

        textoDica.horizontalOverflow = HorizontalWrapMode.Overflow;
        float larguraTexto = textoDica.preferredWidth;

        float largura = Mathf.Clamp(larguraTexto + margemX, LarguraMinima, LarguraMaxima);
        int linhas = Mathf.Max(1, Mathf.CeilToInt(larguraTexto / (largura - margemX)));

        //quebras de linha escritas no texto contam como linhas
        foreach (char c in texto)
            if (c == '\n') linhas++;

        textoDica.horizontalOverflow = linhas > 1 ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
        dicaRect.sizeDelta = new Vector2(largura, margemY + linhas * alturaLinha);
    }

    // ---------- Construção da UI por código ----------

    void Construir()
    {
        //fonte: se puseres um .ttf/.otf (ex.: pixel font) em Assets/Resources com o nome "UIFonte", é usada aqui
        Font fonte = Resources.Load<Font>("UIFonte");
        if (fonte == null) fonte = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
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

        ConstruirPrompt(canvasGO.transform, fonte);
        ConstruirDica(canvasGO.transform, fonte);
    }

    //tecla [E]: contorno escuro, face creme e "profundidade" de tecla em areia, com uma setinha para o objeto
    void ConstruirPrompt(Transform canvas, Font fonte)
    {
        RectTransform face = CriarPainel(canvas, "PromptE", new Vector2(60f, 60f), 4f,
            Preto, Creme, Creme, 0f, Areia, 8f);

        prompt = (RectTransform)face.parent;
        promptGO = prompt.gameObject;
        prompt.pivot = new Vector2(0.5f, 0f);

        //setinha: um quadrado rodado 45 graus, por trás da tecla (só aparece a ponta de baixo)
        RectTransform seta = CriarRetangulo(prompt, "Seta", Preto);
        seta.sizeDelta = new Vector2(20f, 20f);
        seta.anchoredPosition = new Vector2(0f, -30f);
        seta.localRotation = Quaternion.Euler(0f, 0f, 45f);
        seta.SetAsFirstSibling();

        Text letra = CriarTexto(face, "Letra", fonte, 36, FontStyle.Bold);
        letra.text = "E";
        letra.color = Preto;
        Esticar(letra.rectTransform, 0f, 0f);
        letra.rectTransform.offsetMin = new Vector2(0f, 8f); //acima do relevo da tecla

        promptGO.SetActive(false);
    }

    //mensagem: fundo azul translúcido, contorno escuro e moldura fina em malva, texto creme com sombra.
    //Contorno e moldura são faixas (e não retângulos cheios por trás), para a transparência não "somar" cores.
    void ConstruirDica(Transform canvas, Font fonte)
    {
        GameObject raizGO = new GameObject("Dica", typeof(RectTransform), typeof(CanvasGroup));
        raizGO.transform.SetParent(canvas, false);

        dicaRect = raizGO.GetComponent<RectTransform>();
        float ancora = DicaNoTopo ? 1f : 0f;
        dicaRect.anchorMin = new Vector2(0.5f, ancora);
        dicaRect.anchorMax = new Vector2(0.5f, ancora);
        dicaRect.pivot = new Vector2(0.5f, ancora);
        dicaRect.sizeDelta = new Vector2(LarguraMinima, 74f);

        painelDica = raizGO.GetComponent<CanvasGroup>();
        painelDica.alpha = 0f;
        painelDica.interactable = false;
        painelDica.blocksRaycasts = false;

        RectTransform fundo = CriarRetangulo(dicaRect, "Fundo", ComAlfa(AzulEscuro, OpacidadeFundo));
        Esticar(fundo, 0f, 0f);

        CriarContorno(dicaRect, "Contorno", 0f, 4f, ComAlfa(Preto, OpacidadeContorno));
        CriarContorno(dicaRect, "Moldura", 8f, 2f, ComAlfa(MalvaEscuro, 0.8f));

        textoDica = CriarTexto(dicaRect, "Texto", fonte, 26, FontStyle.Normal);
        textoDica.color = Creme;
        Esticar(textoDica.rectTransform, 40f, 14f);

        Shadow sombra = textoDica.gameObject.AddComponent<Shadow>();
        sombra.effectColor = Preto;
        sombra.effectDistance = new Vector2(2f, -2f);

        AplicarAlphaDica(0f);
    }

    // ---------- Ajudantes ----------

    static Color Cor(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color cor);
        return cor;
    }

    static Color ComAlfa(Color cor, float alfa)
    {
        cor.a = alfa;
        return cor;
    }

    static RectTransform CriarRetangulo(Transform pai, string nome, Color cor)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(pai, false);

        Image imagem = go.GetComponent<Image>();
        imagem.color = cor;
        imagem.raycastTarget = false;

        return go.GetComponent<RectTransform>();
    }

    //quatro faixas que formam um contorno, recuado 'recuo' do limite do pai
    static void CriarContorno(Transform pai, string nome, float recuo, float espessura, Color cor)
    {
        RectTransform moldura = new GameObject(nome, typeof(RectTransform)).GetComponent<RectTransform>();
        moldura.SetParent(pai, false);
        Esticar(moldura, recuo, recuo);

        RectTransform topo = CriarRetangulo(moldura, "Topo", cor);
        topo.anchorMin = new Vector2(0f, 1f);
        topo.anchorMax = new Vector2(1f, 1f);
        topo.pivot = new Vector2(0.5f, 1f);
        topo.sizeDelta = new Vector2(0f, espessura);
        topo.anchoredPosition = Vector2.zero;

        RectTransform baixo = CriarRetangulo(moldura, "Baixo", cor);
        baixo.anchorMin = new Vector2(0f, 0f);
        baixo.anchorMax = new Vector2(1f, 0f);
        baixo.pivot = new Vector2(0.5f, 0f);
        baixo.sizeDelta = new Vector2(0f, espessura);
        baixo.anchoredPosition = Vector2.zero;

        //as faixas laterais não incluem os cantos (já cobertos pelo topo e pelo fundo)
        RectTransform esquerda = CriarRetangulo(moldura, "Esquerda", cor);
        esquerda.anchorMin = new Vector2(0f, 0f);
        esquerda.anchorMax = new Vector2(0f, 1f);
        esquerda.pivot = new Vector2(0f, 0.5f);
        esquerda.sizeDelta = new Vector2(espessura, -2f * espessura);
        esquerda.anchoredPosition = Vector2.zero;

        RectTransform direita = CriarRetangulo(moldura, "Direita", cor);
        direita.anchorMin = new Vector2(1f, 0f);
        direita.anchorMax = new Vector2(1f, 1f);
        direita.pivot = new Vector2(1f, 0.5f);
        direita.sizeDelta = new Vector2(espessura, -2f * espessura);
        direita.anchoredPosition = Vector2.zero;
    }

    //caixa com contorno, fundo e duas faixas opcionais (realce em cima, sombra em baixo) para dar relevo.
    //Devolve a área interior ("Fundo"), onde se põe o conteúdo; o objeto raiz é o pai dela.
    static RectTransform CriarPainel(Transform pai, string nome, Vector2 tamanho, float borda,
                                     Color corBorda, Color corFundo,
                                     Color corRealce, float alturaRealce,
                                     Color corSombra, float alturaSombra)
    {
        RectTransform raiz = CriarRetangulo(pai, nome, corBorda);
        raiz.sizeDelta = tamanho;

        RectTransform fundo = CriarRetangulo(raiz, "Fundo", corFundo);
        Esticar(fundo, borda, borda);

        if (alturaRealce > 0f)
        {
            RectTransform realce = CriarRetangulo(fundo, "Realce", corRealce);
            realce.anchorMin = new Vector2(0f, 1f);
            realce.anchorMax = new Vector2(1f, 1f);
            realce.pivot = new Vector2(0.5f, 1f);
            realce.sizeDelta = new Vector2(0f, alturaRealce);
            realce.anchoredPosition = Vector2.zero;
        }

        if (alturaSombra > 0f)
        {
            RectTransform sombra = CriarRetangulo(fundo, "Sombra", corSombra);
            sombra.anchorMin = new Vector2(0f, 0f);
            sombra.anchorMax = new Vector2(1f, 0f);
            sombra.pivot = new Vector2(0.5f, 0f);
            sombra.sizeDelta = new Vector2(0f, alturaSombra);
            sombra.anchoredPosition = Vector2.zero;
        }

        return fundo;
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