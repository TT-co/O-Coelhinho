using UnityEngine;

//TO DO: rever o método utilizado para recolha de items, por enquanto mantive por contacto direto para ser mais rápido e fluido
// mas podemos trocar para clique de um botão por exemplo (E)
public class ItemColetavel : MonoBehaviour
{
    [SerializeField] private ItemData item;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.TryGetComponent(out Inventario inventario)) 
            return;

        //se o inventário estiver cheio o item fica no cenário
        if (inventario.AdicionarItem(item))
            Destroy(gameObject);
    }
}