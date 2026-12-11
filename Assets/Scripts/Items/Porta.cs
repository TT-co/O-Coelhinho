using UnityEngine;

/*
Pode ser uma porta normal (destrói-se ao abrir) ou a porta do fim do nível (muda de cena).
*/
public class Porta : MonoBehaviour, IInteragivel
{
    [SerializeField] private ItemData chave;

    [TextArea(2, 4)]
    private string mensagem = "Está trancada...";

    [SerializeField] private bool mudaDeNivel;
    [SerializeField] private string cenaDestino;

    [SerializeField] private Transform pontoEscadas;

    public bool PodeInteragir => true;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somAberto;
    [SerializeField] private AudioClip somFechado;

    void Awake() //SAVE
    {
        //SAVE: uma porta que já tinha sido aberta antes do checkpoint guardado fica aberta
        if (!mudaDeNivel && GuardarJogo.FoiUsado(this))
            Destroy(gameObject);
    }

    public void Interagir(GameObject player)
    {
        if (!player.TryGetComponent(out Inventario inventario)) 
            return;

        if (!inventario.UsarItem(chave))
        {
            TocarSom(somFechado);
            InteracaoUI.Instance.MostrarDica(mensagem);
            return;
        }

        TocarSom(somAberto);
        if (mudaDeNivel) 
            GestorNiveis.Instance.IrPara(cenaDestino, pontoEscadas);
        else
        {
            GuardarJogo.MarcarUsado(this); //SAVE
            Destroy(gameObject);
        }
    }

    public void TocarSom(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}
