using UnityEngine;

public class SensorLaser : MonoBehaviour
{
    [SerializeField] private EmissorLaser[] lasersAssociados;

    private bool deveDesligar = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        deveDesligar = true;
        AtualizarLasers();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        deveDesligar = false;
        AtualizarLasers();
    }

    private void AtualizarLasers()
    {
        foreach (EmissorLaser laser in lasersAssociados)
        {
            if (laser != null)
                laser.DefinirLaserAtivo(!deveDesligar);
        }
    }
}