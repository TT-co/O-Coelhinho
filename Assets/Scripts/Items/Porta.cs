using UnityEngine;

/*
Pode ser uma porta normal (destrói-se ao abrir) ou a porta do fim do nível (muda de cena).
*/
public class Porta : MonoBehaviour, IInteragivel
{
    [SerializeField] private ItemData chave;

    [TextArea(2, 4)]
    [SerializeField] private string mensagem = "Está trancada...";


    [SerializeField] private bool mudaDeNivel;
    [SerializeField] private string cenaDestino;

    [SerializeField] private Transform pontoEscadas;

    public bool PodeInteragir => true;




    public void Interagir(GameObject player)
    {
        if (!player.TryGetComponent(out Inventario inventario)) 
            return;

        if (!inventario.UsarItem(chave))
        {
            InteracaoUI.Instance.MostrarDica(mensagem);
            return;
        }

        Debug.Log("Porta aberta com sucesso!");

        if (mudaDeNivel)
            GestorNiveis.Instance.IrPara(cenaDestino, pontoEscadas);
        else
            Destroy(gameObject);
    }
}
