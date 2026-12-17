using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MaquinaCostura : MonoBehaviour
{
    static readonly Color Preto = Cor("08141E");
    static readonly Color AzulEscuro = Cor("0F2A3F");
    static readonly Color Creme = Cor("F6D6BD");
    static readonly Color Areia = Cor("C3A38A");
    static readonly Color MalvaEscuro = Cor("816271");

    [Serializable]
    public class MembroPeluche
    {
        public string nomeMembro;
        public Sprite spriteGuia;
        public GameObject parteNoPeluche;
    }

    [Header("Referências da Costura")]
    [SerializeField] private GameObject painelCostura;
    [SerializeField] private MinijogoCostura costura;
    [SerializeField] private List<MembroPeluche> membros = new List<MembroPeluche>();
    [SerializeField] private UnityEvent aoConcluir;

    [Header("Interação com [E]")]
    [SerializeField] private float raioInteracao = 2.2f;
    [SerializeField] private Vector3 offsetPromptE = new Vector3(0f, 1.3f, 0f);

    [Header("Seleção de Personagem Morto (1 por máquina)")]
    [Tooltip("Arrasta para aqui os GameObjects dos personagens/peluches que podem morrer e ser recuperados.")]
    [SerializeField] private GameObject[] personagensPeluches;
    [SerializeField] private string[] nomesPermitidosFiltro;

    private int idxMembro;
    private bool aDecorrer;
    private bool selecaoAberta;
    private bool jaUsada;
    private int idxSelecao;

    private Transform jogador;
    private GameObject personagemEscolhido;

    private readonly List<GameObject> mortosDisponiveis = new List<GameObject>();
    private readonly List<GameObject> itensMenuSelecao = new List<GameObject>();
    private GameObject painelSelecaoGO;
    private RectTransform contentorSelecao;
    private Font fonteUI;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) jogador = p.transform;

        ConstruirMenuSelecao();
    }

    void OnEnable()
    {
        if (costura != null)
            costura.AoCompletarMembro += AvancarMembro;
    }

    void OnDisable()
    {
        if (costura != null)
            costura.AoCompletarMembro -= AvancarMembro;
    }

    void Update()
    {
        if (selecaoAberta)
        {
            GerirNavegacaoSelecao();
            return;
        }

        if (aDecorrer)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                CancelarCostura();
            return;
        }

        if (jaUsada || Time.timeScale <= 0f)
            return;

        if (jogador == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) jogador = p.transform;
            if (jogador == null) return;
        }

        float dist = Vector2.Distance(jogador.position, transform.position);
        if (dist <= raioInteracao)
        {
            InteracaoUI.Instance.MostrarPrompt(transform.position + offsetPromptE);

            if (Input.GetKeyDown(KeyCode.E))
                AbrirSelecaoPeluche();
        }
    }

    public void AbrirSelecaoPeluche()
    {
        if (jaUsada)
        {
            InteracaoUI.Instance.MostrarDica("Esta maquina de costura ja foi usada.", 2.5f);
            return;
        }

        RecolherPersonagensMortos();

        if (mortosDisponiveis.Count == 0)
        {
            InteracaoUI.Instance.MostrarDica("Nao ha nenhum personagem morto para recuperar.", 2.5f);
            return;
        }

        idxSelecao = 0;
        selecaoAberta = true;
        EstadoJogo.Bloquear();
        PreencherListaSelecao();
        painelSelecaoGO.SetActive(true);
    }

    public void FecharSelecaoPeluche()
    {
        selecaoAberta = false;
        painelSelecaoGO.SetActive(false);
        EstadoJogo.Libertar();
    }

    private void GerirNavegacaoSelecao()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            FecharSelecaoPeluche();
            return;
        }

        if (mortosDisponiveis.Count == 0)
            return;

        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            idxSelecao = (idxSelecao - 1 + mortosDisponiveis.Count) % mortosDisponiveis.Count;
            AtualizarDestaqueSelecao();
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            idxSelecao = (idxSelecao + 1) % mortosDisponiveis.Count;
            AtualizarDestaqueSelecao();
        }
        else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.E))
        {
            EscolherPersonagem(idxSelecao);
        }
    }

    private void EscolherPersonagem(int indice)
    {
        if (indice < 0 || indice >= mortosDisponiveis.Count)
            return;

        personagemEscolhido = mortosDisponiveis[indice];
        selecaoAberta = false;
        painelSelecaoGO.SetActive(false);

        IniciarRecuperacaoPeluche();
    }

    public void IniciarRecuperacaoPeluche()
    {
        if (membros == null || membros.Count == 0 || costura == null)
            return;

        foreach (MembroPeluche m in membros)
        {
            if (m != null && m.parteNoPeluche != null)
                m.parteNoPeluche.SetActive(false);
        }

        idxMembro = 0;
        aDecorrer = true;
        EstadoJogo.Bloquear();

        if (painelCostura != null)
            painelCostura.SetActive(true);

        CarregarMembroAtual();
    }

    public void IniciarComLista(List<MembroPeluche> membrosDoPeluche)
    {
        if (membrosDoPeluche == null || membrosDoPeluche.Count == 0)
            return;

        membros = membrosDoPeluche;
        IniciarRecuperacaoPeluche();
    }

    private void CancelarCostura()
    {
        aDecorrer = false;
        personagemEscolhido = null;

        if (painelCostura != null)
            painelCostura.SetActive(false);

        EstadoJogo.Libertar();
    }

    private void CarregarMembroAtual()
    {
        if (!aDecorrer || idxMembro >= membros.Count)
            return;

        MembroPeluche atual = membros[idxMembro];
        if (atual == null)
        {
            AvancarMembro();
            return;
        }

        costura.ConfigurarMembro(atual.spriteGuia, atual.parteNoPeluche);
    }

    private void AvancarMembro()
    {
        if (!aDecorrer)
            return;

        idxMembro++;

        if (idxMembro >= membros.Count)
        {
            ConcluirPeluche();
            return;
        }

        CarregarMembroAtual();
    }

    private void ConcluirPeluche()
    {
        aDecorrer = false;
        jaUsada = true;

        if (painelCostura != null)
            painelCostura.SetActive(false);

        if (personagemEscolhido != null)
        {
            AplicarRecuperacao(personagemEscolhido);
            InteracaoUI.Instance.MostrarDica($"{personagemEscolhido.name} foi recuperado!", 3f);
            personagemEscolhido = null;
        }

        EstadoJogo.Libertar();
        aoConcluir?.Invoke();
    }

    private void RecolherPersonagensMortos()
    {
        mortosDisponiveis.Clear();

        if (personagensPeluches == null)
            return;

        for (int i = 0; i < personagensPeluches.Length; i++)
        {
            GameObject go = personagensPeluches[i];
            if (go == null)
                continue;

            if (nomesPermitidosFiltro != null && nomesPermitidosFiltro.Length > 0 && !NomePermitido(go.name))
                continue;

            if (EstaMorto(go))
                mortosDisponiveis.Add(go);
        }
    }

    private bool NomePermitido(string nomeObjeto)
    {
        for (int i = 0; i < nomesPermitidosFiltro.Length; i++)
        {
            if (!string.IsNullOrEmpty(nomesPermitidosFiltro[i]) &&
                string.Equals(nomesPermitidosFiltro[i], nomeObjeto, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    private static bool EstaMorto(GameObject go)
    {
        if (!go.activeInHierarchy)
            return true;

        MonoBehaviour[] comps = go.GetComponents<MonoBehaviour>();
        for (int i = 0; i < comps.Length; i++)
        {
            MonoBehaviour comp = comps[i];
            if (comp == null) continue;

            Type t = comp.GetType();
            PropertyInfo propMorto = t.GetProperty("EstaMorto") ?? t.GetProperty("Morto") ?? t.GetProperty("IsDead");
            if (propMorto != null && propMorto.PropertyType == typeof(bool))
            {
                if ((bool)propMorto.GetValue(comp))
                    return true;
            }

            PropertyInfo propVida = t.GetProperty("VidaAtual") ?? t.GetProperty("Vida");
            if (propVida != null && propVida.PropertyType == typeof(int))
            {
                if ((int)propVida.GetValue(comp) <= 0)
                    return true;
            }
        }

        return false;
    }

    private static void AplicarRecuperacao(GameObject go)
    {
        if (!go.activeSelf)
            go.SetActive(true);

        MonoBehaviour[] comps = go.GetComponents<MonoBehaviour>();
        for (int i = 0; i < comps.Length; i++)
        {
            MonoBehaviour comp = comps[i];
            if (comp == null) continue;

            MethodInfo metodo = comp.GetType().GetMethod("RestaurarVida")
                             ?? comp.GetType().GetMethod("Reviver")
                             ?? comp.GetType().GetMethod("Recuperar")
                             ?? comp.GetType().GetMethod("Curar");

            if (metodo != null && metodo.GetParameters().Length == 0)
            {
                metodo.Invoke(comp, null);
                break;
            }
        }
    }

    // ---------- UI de Seleção ----------

    private void ConstruirMenuSelecao()
    {
        fonteUI = Resources.Load<Font>("BoldPixels")
               ?? Resources.Load<Font>("BoldPixels/Assets/font/BoldPixels")
               ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        GameObject canvasGO = new GameObject("Canvas_SelecaoPelucheCostura", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.transform.SetParent(transform, false);

        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 175;

        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        painelSelecaoGO = new GameObject("PainelSelecaoPeluche", typeof(RectTransform), typeof(Image));
        painelSelecaoGO.transform.SetParent(canvasGO.transform, false);
        RectTransform rtFundo = painelSelecaoGO.GetComponent<RectTransform>();
        rtFundo.anchorMin = Vector2.zero;
        rtFundo.anchorMax = Vector2.one;
        rtFundo.offsetMin = Vector2.zero;
        rtFundo.offsetMax = Vector2.zero;
        painelSelecaoGO.GetComponent<Image>().color = new Color(0.03f, 0.08f, 0.12f, 0.8f);

        GameObject caixa = new GameObject("CaixaSelecao", typeof(RectTransform), typeof(Image));
        caixa.transform.SetParent(painelSelecaoGO.transform, false);
        RectTransform rtCaixa = caixa.GetComponent<RectTransform>();
        rtCaixa.sizeDelta = new Vector2(680f, 420f);
        caixa.GetComponent<Image>().color = AzulEscuro;

        GameObject tituloGO = new GameObject("Titulo", typeof(RectTransform), typeof(Text));
        tituloGO.transform.SetParent(caixa.transform, false);
        Text txtTitulo = tituloGO.GetComponent<Text>();
        txtTitulo.font = fonteUI;
        txtTitulo.fontSize = 34;
        txtTitulo.color = Creme;
        txtTitulo.alignment = TextAnchor.MiddleCenter;
        txtTitulo.text = "QUAL PELUCHE QUERES RECUPERAR?";
        RectTransform rtTit = tituloGO.GetComponent<RectTransform>();
        rtTit.anchorMin = new Vector2(0f, 1f);
        rtTit.anchorMax = new Vector2(1f, 1f);
        rtTit.pivot = new Vector2(0.5f, 1f);
        rtTit.sizeDelta = new Vector2(0f, 75f);
        rtTit.anchoredPosition = new Vector2(0f, -15f);

        GameObject listaGO = new GameObject("ListaMortos", typeof(RectTransform), typeof(VerticalLayoutGroup));
        listaGO.transform.SetParent(caixa.transform, false);
        contentorSelecao = listaGO.GetComponent<RectTransform>();
        contentorSelecao.anchorMin = new Vector2(0f, 0f);
        contentorSelecao.anchorMax = new Vector2(1f, 1f);
        contentorSelecao.offsetMin = new Vector2(40f, 75f);
        contentorSelecao.offsetMax = new Vector2(-40f, -100f);

        VerticalLayoutGroup vlg = listaGO.GetComponent<VerticalLayoutGroup>();
        vlg.spacing = 12f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        GameObject rodapeGO = new GameObject("Rodape", typeof(RectTransform), typeof(Text));
        rodapeGO.transform.SetParent(caixa.transform, false);
        Text txtRodape = rodapeGO.GetComponent<Text>();
        txtRodape.font = fonteUI;
        txtRodape.fontSize = 24;
        txtRodape.color = Areia;
        txtRodape.alignment = TextAnchor.MiddleCenter;
        txtRodape.text = "[Setas] Escolher   [Enter / E] Confirmar   [ESC] Sair";
        RectTransform rtRod = rodapeGO.GetComponent<RectTransform>();
        rtRod.anchorMin = new Vector2(0f, 0f);
        rtRod.anchorMax = new Vector2(1f, 0f);
        rtRod.pivot = new Vector2(0.5f, 0f);
        rtRod.sizeDelta = new Vector2(0f, 55f);
        rtRod.anchoredPosition = new Vector2(0f, 12f);

        painelSelecaoGO.SetActive(false);
    }

    private void PreencherListaSelecao()
    {
        for (int i = 0; i < itensMenuSelecao.Count; i++)
        {
            if (itensMenuSelecao[i] != null)
                Destroy(itensMenuSelecao[i]);
        }
        itensMenuSelecao.Clear();

        for (int i = 0; i < mortosDisponiveis.Count; i++)
        {
            int idx = i;
            GameObject itemGO = new GameObject($"Opcao_{i}", typeof(RectTransform), typeof(Image), typeof(Button));
            itemGO.transform.SetParent(contentorSelecao, false);
            itemGO.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 60f);

            Button btn = itemGO.GetComponent<Button>();
            btn.onClick.AddListener(() => EscolherPersonagem(idx));

            GameObject txtGO = new GameObject("Texto", typeof(RectTransform), typeof(Text));
            txtGO.transform.SetParent(itemGO.transform, false);
            Text t = txtGO.GetComponent<Text>();
            t.font = fonteUI;
            t.fontSize = 30;
            t.alignment = TextAnchor.MiddleCenter;
            t.raycastTarget = false;
            t.text = mortosDisponiveis[i].name;

            RectTransform rtTxt = txtGO.GetComponent<RectTransform>();
            rtTxt.anchorMin = Vector2.zero;
            rtTxt.anchorMax = Vector2.one;
            rtTxt.offsetMin = Vector2.zero;
            rtTxt.offsetMax = Vector2.zero;

            itensMenuSelecao.Add(itemGO);
        }

        AtualizarDestaqueSelecao();
    }

    private void AtualizarDestaqueSelecao()
    {
        for (int i = 0; i < itensMenuSelecao.Count; i++)
        {
            GameObject go = itensMenuSelecao[i];
            if (go == null) continue;

            bool sel = (i == idxSelecao);
            go.GetComponent<Image>().color = sel ? MalvaEscuro : Preto;
            Text t = go.GetComponentInChildren<Text>();
            if (t != null) t.color = sel ? Creme : Areia;
        }
    }

    private static Color Cor(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color c);
        return c;
    }
}