using UnityEngine;

public class Porta : MonoBehaviour
{
    public string chave = "Chave";

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Trigger");
        Inventario inventario = collision.GetComponent<Inventario>();

        if (inventario != null)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (inventario.UsarItem(chave))
                {
                    Debug.Log("Porta aberta com sucesso!");
                    Destroy(gameObject); //TO DO: ponderar o efeito que queremos, pensei em talvez a porta abrir entrarmos e haver uma animação do peluche atual a descer as escadas
                }
                else
                {
                    Debug.Log("Tens de selecionar a chave correta no inventário para abrir esta porta!");
                }
            }
        }
    }
}