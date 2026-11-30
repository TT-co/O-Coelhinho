using UnityEngine;

public class ItemColetavel : MonoBehaviour, IInteragivel
{
    [SerializeField] private ItemData item;
    [SerializeField] private bool mostrarMensagem = true;
    [SerializeField] private string mensagem = "Inventário cheio!";

    public bool PodeInteragir => item != null;

    public void Interagir(GameObject player)
    {
        if (!player.TryGetComponent(out Inventario inventario)) 
            return;

        //se o inventário estiver cheio o item fica no cenário
        if (!inventario.AdicionarItem(item))
        {
            InteracaoUI.Instance.MostrarDica(mensagem, 2.5f);
            return;
        }

        if(mostrarMensagem)
        {
            string nome = string.IsNullOrEmpty(item.nome) ? item.name : item.nome;
            InteracaoUI.Instance.MostrarDica("Apanhaste: " + nome, 2f);
        }

        Destroy(gameObject);
    }
}