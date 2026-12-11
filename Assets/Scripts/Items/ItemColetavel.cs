using UnityEngine;

public class ItemColetavel : MonoBehaviour, IInteragivel
{
    [SerializeField] private ItemData item;
    [SerializeField] private bool mostrarMensagem = true;
    [SerializeField] private string mensagem = "Inventário cheio!";

    public bool PodeInteragir => item != null;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip som;

    void Awake() //SAVE
    {
        //SAVE: se o item já tinha sido apanhado antes do checkpoint guardado, não volta a aparecer
        if (GuardarJogo.FoiUsado(this))
            Destroy(gameObject);
    }

    public void Interagir(GameObject player)
    {
        if (!player.TryGetComponent(out Inventario inventario)) 
            return;

        //se o inventário estiver cheio o item fica no cenário
        if (!inventario.AdicionarItem(item))
        {
            Debug.Log(inventario);
            InteracaoUI.Instance.MostrarDica(mensagem, 2.5f);
            return;
        }

        GuardarJogo.MarcarUsado(this); //SAVE

        if(mostrarMensagem)
        {
            string nome = string.IsNullOrEmpty(item.nome) ? item.name : item.nome;
            InteracaoUI.Instance.MostrarDica("Apanhaste: " + nome, 2f);
        }

        TocarSom(som);
        Destroy(gameObject);
    }

    public void TocarSom(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}