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

            if (slots[i].icone != null)
                slots[i].icone.sprite = item.sprite;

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
            slots[slotSelecionado].icone.sprite = null;

        if (slots[slotSelecionado].btnSlot != null)
            slots[slotSelecionado].btnSlot.gameObject.SetActive(false);

        EsconderPainelSeVazio();
        return true;
    }

    void EsconderPainelSeVazio()
    {
        for (int i = 0; i < slots.Length; i++)
            if (slots[i].item != null) 
                return;

        if (inventario != null)
            inventario.SetActive(false);
    }
}
