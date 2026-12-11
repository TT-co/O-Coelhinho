using System.Collections;
using UnityEngine;

public class AmbienteZona : MonoBehaviour
{
    [SerializeField] private AudioSource audioExterior;
    [SerializeField] private AudioSource audioInterior;
    [SerializeField] private float volumeMaximo = 0.6f;
    [SerializeField] private float velocidadeFade = 2f;

    private bool noInterior;
    private Coroutine rotinaFade;

    void Start()
    {
        if (audioExterior != null)
        {
            audioExterior.loop = true;
            audioExterior.volume = noInterior ? 0f : volumeMaximo;
            if (!audioExterior.isPlaying) audioExterior.Play();
        }

        if (audioInterior != null)
        {
            audioInterior.loop = true;
            audioInterior.volume = noInterior ? volumeMaximo : 0f;
            if (!audioInterior.isPlaying) audioInterior.Play();
        }
    }

    public void DefinirZonaInterior(bool interior)
    {
        noInterior = interior;

        if (rotinaFade != null)
            StopCoroutine(rotinaFade);

        rotinaFade = StartCoroutine(TransicionarVolumes());
    }

    private IEnumerator TransicionarVolumes()
    {
        float alvoExterior = noInterior ? 0f : volumeMaximo;
        float alvoInterior = noInterior ? volumeMaximo : 0f;

        while (true)
        {
            bool terminou = true;

            if (audioExterior != null)
            {
                audioExterior.volume = Mathf.MoveTowards(
                    audioExterior.volume, alvoExterior, velocidadeFade * Time.unscaledDeltaTime);
                if (!Mathf.Approximately(audioExterior.volume, alvoExterior))
                    terminou = false;
            }

            if (audioInterior != null)
            {
                audioInterior.volume = Mathf.MoveTowards(
                    audioInterior.volume, alvoInterior, velocidadeFade * Time.unscaledDeltaTime);
                if (!Mathf.Approximately(audioInterior.volume, alvoInterior))
                    terminou = false;
            }

            if (terminou)
                break;

            yield return null;
        }
    }
}