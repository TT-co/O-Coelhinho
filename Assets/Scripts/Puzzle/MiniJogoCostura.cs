using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MinijogoCostura : MonoBehaviour
{
    [Header("Guia do Traco")]
    [SerializeField] private List<RectTransform> pontosGuia = new List<RectTransform>();
    [SerializeField] private float raioAceitacao = 55f;

    [Header("Pontos e Linha")]
    [SerializeField] private bool mostrarPontos = true;
    [SerializeField] private float tamPonto = 14f;
    [SerializeField] private Color corPendente = Color.black;
    [SerializeField] private Color corFeito = new Color(0.85f, 0.18f, 0.22f, 1f);

    [SerializeField] private bool desenharLinha = true;
    [SerializeField] private float espLinha = 6f;
    [SerializeField] private Color corLinha = new Color(0.9f, 0.15f, 0.2f, 1f);

    [Header("Feedback")]
    [SerializeField] private Image imgGuia;
    [SerializeField] private GameObject partePeluche;
    [SerializeField] private Slider barra;

    public event Action AoCompletarMembro;
    public event Action AoCancelar;

    private readonly List<Image> marcadores = new List<Image>();
    private readonly List<RectTransform> segmentos = new List<RectTransform>();
    private RectTransform segRato;
    private RectTransform area;
    private Canvas canvasPai;
    private Camera camUi;
    private int idx;

    void Awake()
    {
        canvasPai = GetComponentInParent<Canvas>();
        if (canvasPai != null && canvasPai.renderMode != RenderMode.ScreenSpaceOverlay)
            camUi = canvasPai.worldCamera;

        PrepararArea();
    }

    void OnEnable()
    {
        PrepararArea();
        ReiniciarTraco();
    }

    void OnDisable()
    {
        LimparVisual();
    }

    public void ConfigurarMembro(Sprite spriteGuia, GameObject objetoPeluche)
    {
        if (imgGuia != null)
        {
            if (spriteGuia != null) imgGuia.sprite = spriteGuia;
            imgGuia.gameObject.SetActive(spriteGuia != null);
        }

        partePeluche = objetoPeluche;
        if (partePeluche != null)
            partePeluche.SetActive(false);

        ReiniciarTraco();
    }

    public void ReiniciarTraco()
    {
        idx = 0;
        AtualizarBarra();
        CriarMarcadores();
        AtualizarLinha(false, Vector2.zero);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            gameObject.SetActive(false);
            AoCancelar?.Invoke();
            return;
        }

        if (!enabled || !gameObject.activeInHierarchy || pontosGuia == null || pontosGuia.Count == 0 || idx >= pontosGuia.Count)
            return;

        bool aArrastar = Input.GetMouseButton(0);
        Vector2 posRato = Input.mousePosition;

        if (aArrastar)
        {
            RectTransform alvo = pontosGuia[idx];
            if (alvo != null)
            {
                Vector2 posPonto = RectTransformUtility.WorldToScreenPoint(camUi, alvo.position);
                if (Vector2.Distance(posRato, posPonto) <= raioAceitacao)
                {
                    if (idx < marcadores.Count && marcadores[idx] != null)
                        marcadores[idx].color = corFeito;

                    idx++;
                    AtualizarBarra();

                    if (idx >= pontosGuia.Count)
                    {
                        AtualizarLinha(false, Vector2.zero);
                        ConcluirMembro();
                        return;
                    }
                }
            }
        }

        AtualizarLinha(aArrastar && idx > 0, posRato);
    }

    private void PrepararArea()
    {
        if (area != null)
            return;

        GameObject go = new GameObject("OverlayTracoCostura", typeof(RectTransform));
        go.transform.SetParent(transform, false);
        area = go.GetComponent<RectTransform>();
        area.anchorMin = Vector2.zero;
        area.anchorMax = Vector2.one;
        area.offsetMin = Vector2.zero;
        area.offsetMax = Vector2.zero;
        area.SetAsLastSibling();

        if (desenharLinha)
        {
            GameObject ratoGo = new GameObject("LinhaVermelhaRato", typeof(RectTransform), typeof(Image));
            ratoGo.transform.SetParent(area, false);
            segRato = ratoGo.GetComponent<RectTransform>();
            segRato.pivot = new Vector2(0f, 0.5f);

            Image img = ratoGo.GetComponent<Image>();
            img.color = corLinha;
            img.raycastTarget = false;
            ratoGo.SetActive(false);
        }
    }

    private void CriarMarcadores()
    {
        LimparMarcadores();
        if (!mostrarPontos || area == null || pontosGuia == null)
            return;

        for (int i = 0; i < pontosGuia.Count; i++)
        {
            RectTransform pt = pontosGuia[i];
            if (pt == null) continue;

            GameObject go = new GameObject($"PontoGuia_{i + 1}", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(area, false);

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(tamPonto, tamPonto);

            Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(camUi, pt.position);
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(area, screenPos, camUi, out Vector2 localPos))
                rt.anchoredPosition = localPos;

            Image img = go.GetComponent<Image>();
            img.color = corPendente;
            img.raycastTarget = false;
            marcadores.Add(img);
        }
    }

    private void AtualizarLinha(bool mostrarRato, Vector2 posRatoScreen)
    {
        if (!desenharLinha || area == null || pontosGuia == null)
            return;

        int feitos = Mathf.Max(0, idx - 1);
        GarantirSegmentos(feitos);

        for (int i = 0; i < segmentos.Count; i++)
        {
            RectTransform seg = segmentos[i];
            if (i < feitos && pontosGuia[i] != null && pontosGuia[i + 1] != null)
            {
                seg.gameObject.SetActive(true);
                PosicionarSegmento(seg, ParaLocal(pontosGuia[i].position), ParaLocal(pontosGuia[i + 1].position), espLinha);
            }
            else
            {
                seg.gameObject.SetActive(false);
            }
        }

        if (segRato != null)
        {
            if (mostrarRato && idx > 0 && idx < pontosGuia.Count && pontosGuia[idx - 1] != null)
            {
                segRato.gameObject.SetActive(true);
                Vector2 pA = ParaLocal(pontosGuia[idx - 1].position);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(area, posRatoScreen, camUi, out Vector2 pB);
                PosicionarSegmento(segRato, pA, pB, espLinha);
            }
            else
            {
                segRato.gameObject.SetActive(false);
            }
        }
    }

    private void GarantirSegmentos(int qtd)
    {
        while (segmentos.Count < qtd)
        {
            GameObject go = new GameObject($"Linha_{segmentos.Count + 1}", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(area, false);
            go.transform.SetAsFirstSibling();

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.pivot = new Vector2(0f, 0.5f);

            Image img = go.GetComponent<Image>();
            img.color = corLinha;
            img.raycastTarget = false;
            segmentos.Add(rt);
        }
    }

    private Vector2 ParaLocal(Vector3 worldPos)
    {
        Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(camUi, worldPos);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(area, screenPos, camUi, out Vector2 local);
        return local;
    }

    private static void PosicionarSegmento(RectTransform seg, Vector2 a, Vector2 b, float esp)
    {
        Vector2 diff = b - a;
        seg.anchoredPosition = a;
        seg.sizeDelta = new Vector2(diff.magnitude, esp);
        seg.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg);
    }

    private void LimparMarcadores()
    {
        for (int i = 0; i < marcadores.Count; i++)
        {
            if (marcadores[i] != null)
                Destroy(marcadores[i].gameObject);
        }
        marcadores.Clear();
    }

    private void LimparVisual()
    {
        LimparMarcadores();
        for (int i = 0; i < segmentos.Count; i++)
        {
            if (segmentos[i] != null)
                Destroy(segmentos[i].gameObject);
        }
        segmentos.Clear();

        if (segRato != null)
            segRato.gameObject.SetActive(false);
    }

    private void AtualizarBarra()
    {
        if (barra == null || pontosGuia == null || pontosGuia.Count == 0)
            return;

        barra.maxValue = pontosGuia.Count;
        barra.value = idx;
    }

    private void ConcluirMembro()
    {
        if (partePeluche != null)
            partePeluche.SetActive(true);

        AoCompletarMembro?.Invoke();
    }
}