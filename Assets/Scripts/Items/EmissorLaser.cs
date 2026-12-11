using UnityEngine;

public class EmissorLaser : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private Transform pontoDisparo;
    [SerializeField] private LineRenderer linhaLaser;

    [Header("Configuração do Raio")]
    [SerializeField] private float distanciaMaxima = 15f;
    [SerializeField] private LayerMask camadasBloqueio; // Chão, paredes, caixas
    private string tagJogador = "Player";

    private bool energiaLigada = true;

    private bool laserAtivo = true;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip som;


    void Update()
    {
        if (!laserAtivo || pontoDisparo == null)
        {
            if (linhaLaser != null)
                linhaLaser.enabled = false;

            return;
        }

        if (linhaLaser != null)
            linhaLaser.enabled = true;

        TocarSom(som);

        Vector2 origem = pontoDisparo.position;
        Vector2 direcao = pontoDisparo.right;

        // Deteta o primeiro obstáculo (chão, parede ou caixa)
        RaycastHit2D hitObstaculo = Physics2D.Raycast(origem, direcao, distanciaMaxima, camadasBloqueio);
        Vector2 pontoFim = hitObstaculo.collider != null ? hitObstaculo.point : origem + direcao * distanciaMaxima;

        float distanciaAteObstaculo = Vector2.Distance(origem, pontoFim);

        // Verifica se o jogador está no caminho antes do obstáculo
        RaycastHit2D hitJogador = Physics2D.Raycast(origem, direcao, distanciaAteObstaculo);
        if (hitJogador.collider != null && hitJogador.collider.CompareTag(tagJogador))
        {
            hitJogador.collider.GetComponent<PlayerHealth>()?.ReceberDano(1);
            Debug.Log("Jogador atingido pelo laser!");
        }

        //atualiza o visual do feixe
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
        if (!laserAtivo && linhaLaser != null)
            linhaLaser.enabled = false;
    }

    // Chamar quando o painel elétrico desligar a energia da sala/zona
    public void DesligarEnergia()
    {
        energiaLigada = false;
        AtualizarEstado();
    }

    private void AtualizarEstado()
    {
        bool ativo = energiaLigada;

        DefinirLaserAtivo(ativo);
        
        if (!ativo)
            desligarLaser();
    }

    public void desligarLaser()
    {
        laserAtivo = false;

        if (linhaLaser != null)
            linhaLaser.enabled = false;
    }

    public void TocarSom(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}