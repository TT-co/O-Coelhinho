using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int vidas = 3;


    public void TomarDano()
    {
        vidas--;
        Debug.Log("Perdeste um coração! Vidas restantes: " + vidas);

        // atualizar a UI dos corações 
        
        if (vidas <= 0)
        {
            Debug.Log("O peluche esgotou as vidas! Game Over temporário.");
            // Lógica de perder um peluche da equipa ou reiniciar do checkpoint
        }
    }
}
