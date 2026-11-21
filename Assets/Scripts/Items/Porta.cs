using UnityEngine;

/*
Pode ser uma porta normal (destrói-se ao abrir) ou a porta do fim do nível (muda de cena).
*/
public class Porta : MonoBehaviour, IInteragivel
{
    [SerializeField] private ItemData chave;

    [SerializeField] private bool mudaDeNivel;
    [SerializeField] private string cenaDestino;

    [SerializeField] private Transform pontoEscadas;

    public void Interagir(GameObject interagidor)
    {
        if (!interagidor.TryGetComponent(out Inventario inventario)) 
            return;

        if (!inventario.UsarItem(chave))
        {
            Debug.Log("Tens de selecionar a chave correta no inventário para abrir esta porta!");
            return;
        }

        Debug.Log("Porta aberta com sucesso!");

        if (mudaDeNivel)
            GestorNiveis.Instance.IrPara(cenaDestino, pontoEscadas);
        else
            Destroy(gameObject);
    }
}
