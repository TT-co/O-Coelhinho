using System;
using UnityEngine;
using UnityEngine.UI;

public class Inventario : MonoBehaviour
{
    [Serializable]
    public struct SlotInventario
    {
        public Button btnSlot;
        [NonSerialized] public ItemData item;
        [NonSerialized] public Image icone;
    }

    [SerializeField] private GameObject inventario; //painel geral
    [SerializeField] private SlotInventario[] slots = new SlotInventario[3];

    private int slotSelecionado;

    void Start()
    {
        //o inventário começa invisível e cada slot só aparece quando tem um item
        if (inventario != null)
            inventario.SetActive(false);

        for (int i = 0; i < slots.Length; i++)
        {
            Button botao = slots[i].btnSlot;
            if (botao == null) 
                continue;

            slots[i].icone = botao.GetComponent<Image>();
            botao.gameObject.SetActive(false);

            int idx = i;
            botao.onClick.AddListener(() => SelecionarSlot(idx));
        }

        RestaurarDoSave(); //SAVE
    }

    void Update()
    {
        if (EstadoJogo.InputBloqueado) 
            return;

        //atalhos de teclado (1, 2, 3...)
        for (int i = 0; i < slots.Length && i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                SelecionarSlot(i);
        }
    }

    public void SelecionarSlot(int idx)
    {
        if (idx < 0 || idx >= slots.Length) 
            return;

        slotSelecionado = idx;

        Button botao = slots[idx].btnSlot;
        if (botao != null && botao.gameObject.activeInHierarchy)
            botao.Select();
    }

    //devolve false se o inventário estiver cheio (o item fica no chão)
    public bool AdicionarItem(ItemData item)
    {
        if (item == null) 
            return false;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].item != null || slots[i].btnSlot == null) continue;

            slots[i].item = item;
            slots[i].btnSlot.gameObject.SetActive(true);

            AplicarIcone(slots[i].btnSlot, slots[i].icone, item);

            if (inventario != null && !inventario.activeSelf)
                inventario.SetActive(true);

            return true;
        }

        return false;
    }

    public bool ItemSelecionadoE(ItemData item)
    {
        return item != null && slots[slotSelecionado].item == item;
    }

    //gasta o item se for o que está selecionado
    public bool UsarItem(ItemData item)
    {
        if (item == null || slots[slotSelecionado].item != item)
            return false;

        slots[slotSelecionado].item = null;

        if (slots[slotSelecionado].icone != null)
        {
            slots[slotSelecionado].icone.sprite = null;
            slots[slotSelecionado].icone.preserveAspect = false;
        }

        if (slots[slotSelecionado].btnSlot != null)
            slots[slotSelecionado].btnSlot.gameObject.SetActive(false);

        EsconderPainel();
        return true;
    }

    public bool TemItem(ItemData item)
    {
        if (item == null || slots == null)
            return false;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].item == item)
                return true;
        }

        return false;
    }

    void EsconderPainel()
    {
        for (int i = 0; i < slots.Length; i++)
            if (slots[i].item != null) 
                return;

        inventario?.SetActive(false);
    }


    // INFO GUARDADAS ---------------------------
    //SAVE: nomes dos itens nos slots, separados por ';' (vazio = slot sem item)
    public string Exportar()
    {
        string[] nomes = new string[slots.Length];

        for (int i = 0; i < slots.Length; i++)
            nomes[i] = slots[i].item != null ? slots[i].item.name : "";

        return string.Join(";", nomes);
    }

    //SAVE: volta a pôr os itens do checkpoint guardado (os ItemData têm de estar em Assets/Resources/Itens)
    void RestaurarDoSave()
    {
        string guardado = GuardarJogo.TomarInventarioPendente();
        if (string.IsNullOrEmpty(guardado)) return;

        foreach (string nome in guardado.Split(';'))
        {
            if (string.IsNullOrEmpty(nome)) continue;

            ItemData item = Resources.Load<ItemData>("Items/" + nome);

            if (item != null)
                AdicionarItem(item);
            else
                Debug.LogWarning("Inventario: não encontrei o item '" + nome + "' em Assets/Resources/Items.");
        }
    }

    //Author: Claude AI
    [Header("Controlo de Tamanho dos Ícones")]
    [SerializeField] private float referenciaPixels = 48f; // tamanho base de referência do sprite
    [SerializeField] private float escalaMinima = 0.5f;   // não encolhe mais que isto
    [SerializeField] private float escalaMaxima = 1.25f;  // não cresce mais que isto
    [SerializeField] private float preenchimentoMaxSlot = 0.85f; // limite dentro do botão

    private void AplicarIcone(Button btn, Image icone, ItemData item)
    {
        if (icone == null || item == null || item.sprite == null)
            return;

        Sprite sp = item.sprite;
        icone.sprite = sp;
        icone.preserveAspect = true;

        // Se o ícone for o próprio botão, não mexe no tamanho do botão
        if (btn != null && icone.gameObject == btn.gameObject)
            return;

        RectTransform rt = icone.rectTransform;
        RectTransform pai = rt.parent as RectTransform;
        if (pai == null)
            return;

        float wSp = Mathf.Max(1f, sp.rect.width);
        float hSp = Mathf.Max(1f, sp.rect.height);

        // Proporção do item em relação a uma referência de pixels, com limites
        float maiorLado = Mathf.Max(wSp, hSp);
        float fator = Mathf.Clamp(maiorLado / Mathf.Max(1f, referenciaPixels), escalaMinima, escalaMaxima);

        float largura = wSp * fator;
        float altura = hSp * fator;

        // Garante que nunca ultrapassa o espaço útil do slot
        float maxW = pai.rect.width * preenchimentoMaxSlot;
        float maxH = pai.rect.height * preenchimentoMaxSlot;
        float ajusteLimite = Mathf.Min(1f, Mathf.Min(maxW / largura, maxH / altura));

        largura *= ajusteLimite;
        altura *= ajusteLimite;

        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, largura);
        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, altura);
    }
}
