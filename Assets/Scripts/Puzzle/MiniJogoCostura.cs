using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MinijogoCostura : MonoBehaviour
{
    [Header("Guia do Traço em UI")]
    [Tooltip("Lista ordenada de pontos (RectTransforms) ao longo do desenho que o rato tem de seguir.")]
    [SerializeField] private List<RectTransform> pontosGuia = new List<RectTransform>();
    [SerializeField] private float raioAceitacaoPixels = 55f;

    [Header("Visual Automático (Pontos Pretos + Linha Vermelha)")]
    [SerializeField] private bool mostrarPontosPretos = true;
    [SerializeField] private float tamanhoPontoPreto = 14f;
    [SerializeField] private Color corPontoPendente = Color.black;
    [SerializeField] private Color corPontoConcluido = new Color(0.85f, 0.18f, 0.22f, 1f);

    [SerializeField] private bool desenharLinhaVermelha = true;
    [SerializeField] private float espessuraLinhaVermelha = 6f;
    [SerializeField] private Color corLinhaVermelha = new Color(0.9f, 0.15f, 0.2f, 1f);

    [Header("Feedback Visual (Opcional)")]
    [SerializeField] private Image imagemGuiaMembro;
    [SerializeField] private GameObject parteEncaixadaNoPeluche;
    [SerializeField] private Slider barraProgresso;

    public event Action AoCompletarMembro;

    private int indiceAtual;
    private Camera camaraUI;
    private Canvas canvasPai;
    private RectTransform areaDesenho;

    private readonly List<Image> marcadoresPontos = new List<Image>();
    private readonly List<RectTransform> segmentosLinha = new List<RectTransform>();
    private RectTransform segmentoRato;

    void Awake()
    {
        canvasPai = GetComponentInParent<Canvas>();
        if (canvasPai != null && canvasPai.renderMode != RenderMode.ScreenSpaceOverlay)
            camaraUI = canvasPai.worldCamera;

        PrepararAreaVisual();
    }

    void OnEnable()
    {
        PrepararAreaVisual();
        ReiniciarTraco();
    }

    void OnDisable()
    {
        LimparVisualTraco();
    }

    public void ConfigurarMembro(Sprite spriteGuia, GameObject objetoPeluche)
    {
        if (imagemGuiaMembro != null && spriteGuia != null)
            imagemGuiaMembro.sprite = spriteGuia;

        parteEncaixadaNoPeluche = objetoPeluche;
        if (parteEncaixadaNoPeluche != null)
            parteEncaixadaNoPeluche.SetActive(false);

        ReiniciarTraco();
    }

    public void ReiniciarTraco()
    {
        indiceAtual = 0;
        AtualizarBarra();
        ConstruirMarcadoresPontos();
        AtualizarLinhaVermelha(mostrarRato: false, Vector2.zero);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            gameObject.SetActive(false);
        }

        if (!enabled || !gameObject.activeInHierarchy || pontosGuia == null || pontosGuia.Count == 0)
            return;

        if (indiceAtual >= pontosGuia.Count)
            return;

        bool aArrastar = Input.GetMouseButton(0);
        Vector2 posRato = Input.mousePosition;

        if (aArrastar)
        {
            RectTransform alvoAtual = pontosGuia[indiceAtual];
            if (alvoAtual != null)
            {
                Vector2 posPontoScreen = RectTransformUtility.WorldToScreenPoint(camaraUI, alvoAtual.position);

                if (Vector2.Distance(posRato, posPontoScreen) <= raioAceitacaoPixels)
                {
                    if (indiceAtual < marcadoresPontos.Count && marcadoresPontos[indiceAtual] != null)
                        marcadoresPontos[indiceAtual].color = corPontoConcluido;

                    indiceAtual++;
                    AtualizarBarra();

                    if (indiceAtual >= pontosGuia.Count)
                    {
                        AtualizarLinhaVermelha(mostrarRato: false, Vector2.zero);
                        ConcluirMembro();
                        return;
                    }
                }
            }
        }

        AtualizarLinhaVermelha(aArrastar && indiceAtual > 0, posRato);
    }

    private void PrepararAreaVisual()
    {
        if (areaDesenho != null)
            return;

        GameObject go = new GameObject("OverlayTracoCostura", typeof(RectTransform));
        go.transform.SetParent(transform, false);
        areaDesenho = go.GetComponent<RectTransform>();
        areaDesenho.anchorMin = Vector2.zero;
        areaDesenho.anchorMax = Vector2.one;
        areaDesenho.offsetMin = Vector2.zero;
        areaDesenho.offsetMax = Vector2.zero;
        areaDesenho.SetAsLastSibling();

        if (desenharLinhaVermelha)
        {
            GameObject segRatoGO = new GameObject("LinhaVermelhaRato", typeof(RectTransform), typeof(Image));
            segRatoGO.transform.SetParent(areaDesenho, false);
            segmentoRato = segRatoGO.GetComponent<RectTransform>();
            segmentoRato.pivot = new Vector2(0f, 0.5f);
            Image img = segRatoGO.GetComponent<Image>();
            img.color = corLinhaVermelha;
            img.raycastTarget = false;
            segRatoGO.SetActive(false);
        }
    }

    private void ConstruirMarcadoresPontos()
    {
        LimparMarcadoresPontos();

        if (!mostrarPontosPretos || areaDesenho == null || pontosGuia == null)
            return;

        for (int i = 0; i < pontosGuia.Count; i++)
        {
            RectTransform pt = pontosGuia[i];
            if (pt == null)
                continue;

            GameObject go = new GameObject($"PontoGuiaVisual_{i + 1}", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(areaDesenho, false);

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(tamanhoPontoPreto, tamanhoPontoPreto);

            Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(camaraUI, pt.position);
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(areaDesenho, screenPos, camaraUI, out Vector2 localPos))
                rt.anchoredPosition = localPos;

            Image img = go.GetComponent<Image>();
            img.color = corPontoPendente;
            img.raycastTarget = false;

            marcadoresPontos.Add(img);
        }
    }

    private void AtualizarLinhaVermelha(bool mostrarRato, Vector2 posRatoScreen)
    {
        if (!desenharLinhaVermelha || areaDesenho == null || pontosGuia == null)
            return;

        int numSegmentosConcluidos = Mathf.Max(0, indiceAtual - 1);
        GarantirQuantidadeSegmentos(numSegmentosConcluidos);

        for (int i = 0; i < segmentosLinha.Count; i++)
        {
            RectTransform seg = segmentosLinha[i];
            if (i < numSegmentosConcluidos && pontosGuia[i] != null && pontosGuia[i + 1] != null)
            {
                seg.gameObject.SetActive(true);
                Vector2 pA = ObterLocalNoOverlay(pontosGuia[i].position);
                Vector2 pB = ObterLocalNoOverlay(pontosGuia[i + 1].position);
                PosicionarSegmento(seg, pA, pB, espessuraLinhaVermelha);
            }
            else
            {
                seg.gameObject.SetActive(false);
            }
        }

        if (segmentoRato != null)
        {
            if (mostrarRato && indiceAtual > 0 && indiceAtual < pontosGuia.Count && pontosGuia[indiceAtual - 1] != null)
            {
                segmentoRato.gameObject.SetActive(true);
                Vector2 ultimoPonto = ObterLocalNoOverlay(pontosGuia[indiceAtual - 1].position);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(areaDesenho, posRatoScreen, camaraUI, out Vector2 ratoLocal);
                PosicionarSegmento(segmentoRato, ultimoPonto, ratoLocal, espessuraLinhaVermelha);
            }
            else
            {
                segmentoRato.gameObject.SetActive(false);
            }
        }
    }

    private void GarantirQuantidadeSegmentos(int necessarios)
    {
        while (segmentosLinha.Count < necessarios)
        {
            GameObject go = new GameObject($"LinhaVermelha_{segmentosLinha.Count + 1}", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(areaDesenho, false);
            go.transform.SetAsFirstSibling(); // fica atrás dos pontos pretos

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.pivot = new Vector2(0f, 0.5f);

            Image img = go.GetComponent<Image>();
            img.color = corLinhaVermelha;
            img.raycastTarget = false;

            segmentosLinha.Add(rt);
        }
    }

    private Vector2 ObterLocalNoOverlay(Vector3 worldPos)
    {
        Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(camaraUI, worldPos);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(areaDesenho, screenPos, camaraUI, out Vector2 local);
        return local;
    }

    private static void PosicionarSegmento(RectTransform seg, Vector2 pontoA, Vector2 pontoB, float espessura)
    {
        Vector2 diff = pontoB - pontoA;
        float distancia = diff.magnitude;
        float angulo = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;

        seg.anchoredPosition = pontoA;
        seg.sizeDelta = new Vector2(distancia, espessura);
        seg.localRotation = Quaternion.Euler(0f, 0f, angulo);
    }

    private void LimparMarcadoresPontos()
    {
        for (int i = 0; i < marcadoresPontos.Count; i++)
        {
            if (marcadoresPontos[i] != null)
                Destroy(marcadoresPontos[i].gameObject);
        }
        marcadoresPontos.Clear();
    }

    private void LimparVisualTraco()
    {
        LimparMarcadoresPontos();

        for (int i = 0; i < segmentosLinha.Count; i++)
        {
            if (segmentosLinha[i] != null)
                Destroy(segmentosLinha[i].gameObject);
        }
        segmentosLinha.Clear();

        if (segmentoRato != null)
            segmentoRato.gameObject.SetActive(false);
    }

    private void AtualizarBarra()
    {
        if (barraProgresso == null || pontosGuia == null || pontosGuia.Count == 0)
            return;

        barraProgresso.maxValue = pontosGuia.Count;
        barraProgresso.value = indiceAtual;
    }

    private void ConcluirMembro()
    {
        if (parteEncaixadaNoPeluche != null)
            parteEncaixadaNoPeluche.SetActive(true);

        AoCompletarMembro?.Invoke();
    }
}