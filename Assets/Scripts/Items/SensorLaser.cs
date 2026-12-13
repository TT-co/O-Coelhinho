using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SensorLaser : MonoBehaviour
{
    [SerializeField] private EmissorLaser[] lasersAssociados;
    [SerializeField] private float tempoAposSair = 2f;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip som;

    private bool emCima;
    private float temporizador;

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Update()
    {
        if (emCima || temporizador <= 0f)
            return;

        temporizador -= Time.deltaTime;
        if (temporizador <= 0f)
        {
            temporizador = 0f;
            DefinirLasers(true);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.transform == transform || other.transform.IsChildOf(transform))
            return;

        emCima = true;
        temporizador = 0f;
        DefinirLasers(false);

        if (audioSource != null && som != null)
            audioSource.PlayOneShot(som);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.transform == transform || other.transform.IsChildOf(transform))
            return;

        emCima = true;
        temporizador = 0f;
        DefinirLasers(false);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.transform == transform || other.transform.IsChildOf(transform))
            return;

        emCima = false;
        temporizador = tempoAposSair;
    }

    private void DefinirLasers(bool ativo)
    {
        if (lasersAssociados == null)
            return;

        foreach (EmissorLaser laser in lasersAssociados)
        {
            if (laser != null)
                laser.DefinirLaserAtivo(ativo);
        }
    }
}