using UnityEngine;

public class SensorLaser : MonoBehaviour
{
    [SerializeField] private EmissorLaser[] lasersAssociados;
    //[SerializeField] private string tagCaixa = "Caixa";

    //private int caixasNoSensor;
    private bool deveDesligar = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        deveDesligar = true;
        //if (!other.CompareTag(tagCaixa)) return;

        //caixasNoSensor++;
        AtualizarLasers();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        deveDesligar = false;
        //if (!other.CompareTag(tagCaixa)) return;

        //caixasNoSensor = Mathf.Max(0, caixasNoSensor - 1);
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