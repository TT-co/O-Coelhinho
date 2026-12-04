using UnityEngine;
using UnityEngine.Events;


/* 
Passagem que pode exigir um item para ser desbloqueada e que, depois de desbloqueada, leva o jogador a outro ponto da cena com um fade curto.
*/
public class PassagemInterativa : MonoBehaviour, IInteragivel
{
    [SerializeField] private ItemData itemNecessario;
    [SerializeField] private bool consumirItem = true;

    //visual ao desbloquear
    [SerializeField] private SpriteRenderer visual;
    [SerializeField] private Sprite spriteDesbloqueada;
    [SerializeField] private Color corDesbloqueada = new Color(0.1f, 0.1f, 0.12f, 0.9f);
    [SerializeField] private UnityEvent aoDesbloquear;

    //passagem
    [SerializeField] private Transform destino;

    private bool desbloqueada;

    [TextArea(2, 4)]
    [SerializeField] private string mensagem;

    public bool PodeInteragir => true;


    void Awake()
    {
        desbloqueada = itemNecessario == null;
    }

    public void Interagir(GameObject player)
    {
        Debug.Log(itemNecessario);
        Debug.Log(desbloqueada);

        if (!desbloqueada)
        {
            TentarDesbloquear(player); //o jogador carrega outra vez em E para passar
            return;
        }

        if (destino != null)
            GestorNiveis.Instance.Passagem(destino.position);
    }

    void TentarDesbloquear(GameObject player)
    {
        if (!player.TryGetComponent(out Inventario inventario)) { Debug.Log("fail");
            return;
        }

        bool temItem = consumirItem
            ? inventario.UsarItem(itemNecessario)
            : inventario.ItemSelecionadoE(itemNecessario);

        if (!temItem)
        {
            InteracaoUI.Instance.MostrarDica(mensagem);
            return;
        }

        desbloqueada = true;

        if (visual != null)
        {
            if (spriteDesbloqueada != null) 
                visual.sprite = spriteDesbloqueada;
            else 
                visual.color = corDesbloqueada;
        }

        aoDesbloquear?.Invoke();
    }
}
