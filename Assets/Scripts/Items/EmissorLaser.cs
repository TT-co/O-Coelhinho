using UnityEngine;

public class EmissorLaser : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private Transform pontoDisparo;
    [SerializeField] private LineRenderer linhaLaser;

    [Header("Configuração do Raio")]
    [SerializeField] private float distanciaMaxima = 25f;
    [SerializeField] private LayerMask camadasBloqueio; // Chão, paredes, caixas
    [SerializeField] private string tagJogador = "Player";

    private bool laserAtivo = true;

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
            // Aqui chamas o teu método de dano/morte do jogador
            // hitJogador.collider.GetComponent<VidaJogador>()?.ReceberDano();
            Debug.Log("Jogador atingido pelo laser!");
        }

        // Atualiza o visual do feixe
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
    }
}