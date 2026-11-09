using UnityEngine;
using UnityEngine.UI;

public class Inventario : MonoBehaviour
{
    [System.Serializable]
    public struct SlotInventario
    {
        [HideInInspector] public string nomeItem;
        public Button btnSlot; 
    }

    public GameObject inventario;
    public SlotInventario[] slots = new SlotInventario[3];
    private int slotSelecionado = 0;

    void Start()
    {
        //garante que o inventário começa totalmente invisível
        if (inventario != null)
            inventario.SetActive(false);


        //desativa individualmente cada slot no início
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].nomeItem = "";

            if (slots[i].btnSlot != null)
            {
                int idx = i;
                slots[i].btnSlot.onClick.AddListener(() => SelecionarSlot(idx));
            }
        }
    }

    void Update()
    {
        //atalhos de teclado (1, 2, 3)
        if (Input.GetKeyDown(KeyCode.Alpha1)) SelecionarSlot(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SelecionarSlot(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SelecionarSlot(2);
    }

    public void SelecionarSlot(int idx)
    {
        if (slots[idx].btnSlot != null)
        {
            slotSelecionado = idx;
            slots[idx].btnSlot.Select();
            Debug.Log("Slot selecionado: " + slotSelecionado);
        }
    }

    public void AdicionarItem(string nomeItem, Sprite spriteItem)
    {
        //mostra o painel geral do inventário assim que apanha o primeiro item
        if (inventario != null && !inventario.activeSelf)
            inventario.SetActive(true);

        for (int i = 0; i < slots.Length; i++)
        {
            if (string.IsNullOrEmpty(slots[i].nomeItem))
            {
                //ativa visualmente este slot no ecrã
                if (slots[i].btnSlot != null) {
                    slots[i].btnSlot.gameObject.SetActive(true);

                    Image img = slots[i].btnSlot.GetComponent<Image>();
                    img.sprite = spriteItem;

                    slots[i].nomeItem = nomeItem;
                }
            }
            break;
        }
    }

    public bool UsarItem(string item)
    {
        if (slots[slotSelecionado].nomeItem == item)
        {
            if (slots[slotSelecionado].btnSlot != null) {
                slots[slotSelecionado].btnSlot.gameObject.SetActive(false);

                Image img = slots[slotSelecionado].btnSlot.GetComponent<Image>();
                img.sprite = null;

                slots[slotSelecionado].nomeItem = "";
            }
                

            //verifica se o inventário ficou totalmente vazio para o desligar também
            isEmpty();
            return true;
        }
        
        return false;
    }

    private void isEmpty()
    {
        bool temItens = false;

        for (int i = 0; i < slots.Length; i++)
        {
            if (!string.IsNullOrEmpty(slots[i].nomeItem))
            {
                temItens = true;
                break;
            }
        }

        //se já não há itens em nenhum slot, esconde o painel principal do inventário
        if (!temItens && inventario != null)
            inventario.SetActive(false);
    }
}