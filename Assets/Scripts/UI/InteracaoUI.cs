using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Prompt [E] por cima do que se pode interagir e mensagens curtas de dica ("Está trancada...").
/// Cria-se sozinho na primeira utilização, com a sua própria UI feita por código (não precisa de estar na cena).
/// Estilo: paleta Nyx8 (a mesma da MaquinaPonto), arestas vivas, contorno escuro grosso e relevo simples,
/// para condizer com o cenário. Quando tiveres arte final, é só trocar as caixas por sprites.
/// </summary>
/// 
/// <remarks>
/// Author: Claude AI
/// </remarks>
/// 
[DefaultExecutionOrder(100)]
public class InteracaoUI : MonoBehaviour
{
    // ---------- Paleta Nyx8 ----------
    static readonly Color Preto = Cor("08141E");        //contornos e sombras
    static readonly Color AzulEscuro = Cor("0F2A3F");   //fundo das mensagens
    static readonly Color Creme = Cor("F6D6BD");        //texto e luz
    static readonly Color Areia = Cor("C3A38A");        //relevo da tecla
    static readonly Color MalvaEscuro = Cor("816271");  //moldura interior

    // ---------- Ajustes da mensagem ----------
    const bool DicaNoTopo = false;
    const float DistanciaDaBorda = 70f;
    const float OpacidadeFundo = 0.72f;
    const float OpacidadeContorno = 0.9f;
    const float LarguraMinima = 320f;
    const float LarguraMaxima = 900f;

    // ---------- Tutorial exclusivo Nível 1 ----------
    const string NomeCenaNivel1 = "Nivel 1";
    const float DistanciaAvisoAtaque = 4.5f;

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

    [SerializeField] private Font fontePersonalizada;

    private RectTransform canvasRect;
    private GameObject promptGO;
    private RectTransform prompt;
    private RectTransform dicaRect;
    private CanvasGroup painelDica;
    [SerializeField] private Text textoDica;
    private Coroutine rotinaDica;

    // Prompt de tutorial ([1] e [F])
    private GameObject promptTutorialGO;
    private RectTransform promptTutorial;
    private Text textoTeclaTutorial;

    private bool mostrarDicaInventario;
    private bool inventarioConcluido;
    private bool ataqueConcluido;
    private RectTransform slot1Inventario;
    private Transform jogadorCache;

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

    public void MostrarPrompt(Vector3 posicaoMundo)
    {
        posicaoPrompt = posicaoMundo;
        promptPedido = true;
    }

    public void MostrarDica(string texto, float duracao = 3.5f)
    {
        if (string.IsNullOrEmpty(texto)) return;

        if (texto.StartsWith("Apanhaste", System.StringComparison.OrdinalIgnoreCase))
            AtivarDicaInventario();

        if (rotinaDica != null) StopCoroutine(rotinaDica);

        textoDica.text = texto;
        AjustarTamanhoDica(texto);
        rotinaDica = StartCoroutine(DicaRotina(duracao));
    }

    // Chama isto quando o jogador apanha um item (só faz efeito no Nível 1)
    public void AtivarDicaInventario(RectTransform slot1 = null)
    {
        if (SceneManager.GetActiveScene().name != NomeCenaNivel1 || inventarioConcluido)
            return;

        if (slot1 != null)
            slot1Inventario = slot1;

        mostrarDicaInventario = true;
    }

    // ---------- Funcionamento ----------

    void LateUpdate()
    {
        bool mostrar = promptPedido && Time.timeScale > 0f;
        promptPedido = false;

        Camera cam = Camera.main;
        if (!mostrar || cam == null)
        {
            if (promptGO.activeSelf) promptGO.SetActive(false);
        }
        else
        {
            Vector3 ecra = cam.WorldToScreenPoint(posicaoPrompt);
            if (ecra.z < 0f)
            {
                if (promptGO.activeSelf) promptGO.SetActive(false);
            }
            else
            {
                if (!promptGO.activeSelf) promptGO.SetActive(true);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, ecra, null, out Vector2 local);
                float flutuar = Mathf.Round(Mathf.Sin(Time.unscaledTime * 4f) * 3f) * 2f;
                prompt.anchoredPosition = new Vector2(Mathf.Round(local.x), Mathf.Round(local.y + flutuar));
            }
        }

        AtualizarTutorialNivel1(cam);
    }

    private void AtualizarTutorialNivel1(Camera cam)
    {
        if (promptTutorialGO == null)
            return;

        // Garantia absoluta: fora do Nível 1 ou com jogo pausado, nunca mostra
        if (Time.timeScale <= 0f || SceneManager.GetActiveScene().name != NomeCenaNivel1 || cam == null)
        {
            if (promptTutorialGO.activeSelf)
                promptTutorialGO.SetActive(false);
            return;
        }

        // 1) Prioridade ao [1] por cima do slot 1 do inventário ao apanhar item
        if (mostrarDicaInventario && !inventarioConcluido)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
            {
                inventarioConcluido = true;
                mostrarDicaInventario = false;
                promptTutorialGO.SetActive(false);
                return;
            }

            if (slot1Inventario == null)
            {
                GameObject slotObj = GameObject.Find("slot_1");
                Debug.Log(slotObj);
                if (slotObj != null) slot1Inventario = slotObj.GetComponent<RectTransform>();
            }

            if (slot1Inventario != null)
            {
                textoTeclaTutorial.text = "1";
                if (!promptTutorialGO.activeSelf) promptTutorialGO.SetActive(true);

                Vector3 posEcra = slot1Inventario.position + new Vector3(0f, 35f, 0f);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, posEcra, null, out Vector2 localUI);
                float flutuar = Mathf.Round(Mathf.Sin(Time.unscaledTime * 4f) * 3f) * 2f;
                promptTutorial.anchoredPosition = new Vector2(Mathf.Round(localUI.x), Mathf.Round(localUI.y + flutuar));
                return;
            }
        }

        // 2) [F] por cima do inimigo patrol quando o jogador se aproxima
        if (!ataqueConcluido)
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                ataqueConcluido = true;
                promptTutorialGO.SetActive(false);
                return;
            }

            if (jogadorCache == null)
            {
                GameObject p = GameObject.FindGameObjectWithTag("Player");
                if (p != null) jogadorCache = p.transform;
            }

            EnemyBase inimigoMaisPerto = EncontrarInimigoProximo();
            if (inimigoMaisPerto != null)
            {
                Vector3 ecraInimigo = cam.WorldToScreenPoint(inimigoMaisPerto.transform.position + new Vector3(0f, 1.4f, 0f));
                if (ecraInimigo.z >= 0f)
                {
                    textoTeclaTutorial.text = "F";
                    if (!promptTutorialGO.activeSelf) promptTutorialGO.SetActive(true);

                    RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, ecraInimigo, null, out Vector2 localInimigo);
                    float flutuar = Mathf.Round(Mathf.Sin(Time.unscaledTime * 4f) * 3f) * 2f;
                    promptTutorial.anchoredPosition = new Vector2(Mathf.Round(localInimigo.x), Mathf.Round(localInimigo.y + flutuar));
                    return;
                }
            }
        }

        if (promptTutorialGO.activeSelf)
            promptTutorialGO.SetActive(false);
    }

    private EnemyBase EncontrarInimigoProximo()
    {
        if (jogadorCache == null)
            return null;

        EnemyBase[] inimigos = FindObjectsByType<EnemyBase>(FindObjectsSortMode.None);
        EnemyBase maisPerto = null;
        float menorDist = DistanciaAvisoAtaque;

        for (int i = 0; i < inimigos.Length; i++)
        {
            EnemyBase e = inimigos[i];
            if (e == null || !e.gameObject.activeInHierarchy || e.VidaAtual <= 0)
                continue;

            float d = Vector2.Distance(jogadorCache.position, e.transform.position);
            if (d <= menorDist)
            {
                menorDist = d;
                maisPerto = e;
            }
        }

        return maisPerto;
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

    void AplicarAlphaDica(float alpha)
    {
        painelDica.alpha = alpha;

        float deslize = (1f - alpha) * 16f;
        float y = DicaNoTopo ? -DistanciaDaBorda + deslize : DistanciaDaBorda - deslize;
        dicaRect.anchoredPosition = new Vector2(0f, Mathf.Round(y));
    }

    void AjustarTamanhoDica(string texto)
    {
        const float margemX = 80f;
        const float margemY = 44f;
        const float alturaLinha = 46f;

        textoDica.horizontalOverflow = HorizontalWrapMode.Overflow;
        float larguraTexto = textoDica.preferredWidth;

        float largura = Mathf.Clamp(larguraTexto + margemX, LarguraMinima, LarguraMaxima);
        int linhas = Mathf.Max(1, Mathf.CeilToInt(larguraTexto / (largura - margemX)));

        foreach (char c in texto)
            if (c == '\n') linhas++;

        textoDica.horizontalOverflow = linhas > 1 ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
        dicaRect.sizeDelta = new Vector2(largura, margemY + linhas * alturaLinha);
    }

    // ---------- Construção da UI por código ----------

    void Construir()
    {
        Font fonte = fontePersonalizada;
        if (fonte == null) fonte = Resources.Load<Font>("BoldPixels");
        if (fonte == null) fonte = Resources.Load<Font>("BoldPixels/Assets/font/BoldPixels");
        if (fonte == null) fonte = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (fonte == null) fonte = Font.CreateDynamicFontFromOSFont("Arial", 24);

        GameObject canvasGO = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler));
        canvasGO.transform.SetParent(transform, false);

        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 150;

        CanvasScaler escala = canvasGO.GetComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1920f, 1080f);
        escala.matchWidthOrHeight = 0.5f;

        canvasRect = canvasGO.GetComponent<RectTransform>();

        ConstruirPrompt(canvasGO.transform, fonte);
        ConstruirPromptTutorial(canvasGO.transform, fonte);
        ConstruirDica(canvasGO.transform, fonte);
    }

    void ConstruirPrompt(Transform canvas, Font fonte)
    {
        RectTransform face = CriarPainel(canvas, "PromptE", new Vector2(68f, 68f), 4f,
            Preto, Creme, Creme, 0f, Areia, 8f);

        prompt = (RectTransform)face.parent;
        promptGO = prompt.gameObject;
        prompt.pivot = new Vector2(0.5f, 0f);

        RectTransform seta = CriarRetangulo(prompt, "Seta", Preto);
        seta.sizeDelta = new Vector2(20f, 20f);
        seta.anchoredPosition = new Vector2(0f, -30f);
        seta.localRotation = Quaternion.Euler(0f, 0f, 45f);
        seta.SetAsFirstSibling();

        Text letra = CriarTexto(face, "Letra", fonte, 42, FontStyle.Normal);
        letra.text = "E";
        letra.color = Preto;
        Esticar(letra.rectTransform, 0f, 0f);
        letra.rectTransform.offsetMin = new Vector2(0f, 8f);

        promptGO.SetActive(false);
    }

    void ConstruirPromptTutorial(Transform canvas, Font fonte)
    {
        RectTransform face = CriarPainel(canvas, "PromptTutorial", new Vector2(68f, 68f), 4f,
            Preto, Creme, Creme, 0f, Areia, 8f);

        promptTutorial = (RectTransform)face.parent;
        promptTutorialGO = promptTutorial.gameObject;
        promptTutorial.pivot = new Vector2(0.5f, 0f);

        RectTransform seta = CriarRetangulo(promptTutorial, "Seta", Preto);
        seta.sizeDelta = new Vector2(20f, 20f);
        seta.anchoredPosition = new Vector2(0f, -30f);
        seta.localRotation = Quaternion.Euler(0f, 0f, 45f);
        seta.SetAsFirstSibling();

        textoTeclaTutorial = CriarTexto(face, "Letra", fonte, 42, FontStyle.Normal);
        textoTeclaTutorial.text = "F";
        textoTeclaTutorial.color = Preto;
        Esticar(textoTeclaTutorial.rectTransform, 0f, 0f);
        textoTeclaTutorial.rectTransform.offsetMin = new Vector2(0f, 8f);

        promptTutorialGO.SetActive(false);
    }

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

        textoDica = CriarTexto(dicaRect, "Texto", fonte, 36, FontStyle.Normal);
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