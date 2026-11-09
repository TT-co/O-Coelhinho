using UnityEngine;

//TO DO: rever o método utilizado para recolha de items, por enquanto mantive por contacto direto para ser mais rápido e fluido
// mas podemos trocar para clique de um botão por exemplo (E)
public class ItemColetavel : MonoBehaviour
{
    //TO DO: por enquanto só coloquei a chave depois dependendo dos puzzles que forem marcados criamos mais items
    public string nomeItem = "Chave";
    public Sprite spriteItem;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Trigger");
        
        //verifica se quem tocou foi o jogador
        Inventario inventario = collision.GetComponent<Inventario>();

        if (inventario != null)
        {
            inventario.AdicionarItem(nomeItem, spriteItem);
            
            //destrói o objeto da chave no cenário
            Destroy(gameObject);
        }
    }
}