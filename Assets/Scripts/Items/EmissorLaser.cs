using UnityEngine;

public class EmissorLaser : MonoBehaviour
{
    [SerializeField] private Transform pontoDisparo;
    [SerializeField] private LineRenderer linhaLaser;

    [SerializeField] private float distanciaMaxima = 15f;
    [SerializeField] private LayerMask camadasBloqueio;
    [SerializeField] private int dano = 1;
    [SerializeField] private float intervaloDano = 0.5f;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip som;

    private bool energiaLigada = true;
    private bool laserAtivo = true;
    private float proximoDano;
    private bool somTocado;

    void Update()
    {
        if (!laserAtivo || !energiaLigada || pontoDisparo == null)
        {
            if (linhaLaser != null)
                linhaLaser.enabled = false;

            somTocado = false;
            return;
        }

        if (linhaLaser != null)
            linhaLaser.enabled = true;

        if (!somTocado && audioSource != null && som != null)
        {
            audioSource.PlayOneShot(som);
            somTocado = true;
        }

        Vector2 origem = pontoDisparo.position;
        Vector2 direcao = pontoDisparo.right;

        RaycastHit2D hitObstaculo = Physics2D.Raycast(origem, direcao, distanciaMaxima, camadasBloqueio);
        Vector2 pontoFim = hitObstaculo.collider != null ? hitObstaculo.point : origem + direcao * distanciaMaxima;
        float distancia = Vector2.Distance(origem, pontoFim);

        RaycastHit2D[] hits = Physics2D.RaycastAll(origem, direcao, distancia);
        for (int i = 0; i < hits.Length; i++)
        {
            Collider2D col = hits[i].collider;
            if (col == null || col.transform == transform || col.transform.IsChildOf(transform))
                continue;

            IDanificavel alvo = col.GetComponentInParent<IDanificavel>();
            if (alvo != null)
            {
                if (Time.time >= proximoDano)
                {
                    alvo.ReceberDano(dano);
                    proximoDano = Time.time + intervaloDano;
                }
                break;
            }
        }

        if (linhaLaser != null)
        {
            linhaLaser.positionCount = 2;
            linhaLaser.SetPosition(0, origem);
            linhaLaser.SetPosition(1, pontoFim);
        }
    }

    public void DefinirLaserAtivo(bool ativo)
    {
        laserAtivo = ativo;
        if (!laserAtivo)
        {
            somTocado = false;
            if (linhaLaser != null)
                linhaLaser.enabled = false;
        }
    }

    public void DesligarEnergia()
    {
        energiaLigada = false;
        DefinirLaserAtivo(false);
    }

    public void LigarEnergia()
    {
        energiaLigada = true;
    }

    public void desligarLaser()
    {
        DefinirLaserAtivo(false);
    }
}