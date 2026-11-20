using UnityEngine;

public class MaquinaPonto : MonoBehaviour
{
    private SpriteRenderer sprite;
    private Color corInativa = new Color(0.506f, 0.384f, 0.443f); // #816271 (Nyx8)
    private Color corAtiva = new Color(0.965f, 0.839f, 0.741f);   // #f6d6bd (Nyx8)

    
    private AudioSource somBaterPonto;

    private bool ativado = false;

    void Start()
    {
        if (sprite== null)
            sprite = GetComponent<SpriteRenderer>();

        if (sprite != null)
            sprite.color = corInativa;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!ativado && other.CompareTag("Player"))
            AtivarMaquina();
    }

    void AtivarMaquina()
    {
        ativado = true;

        //guarda a posição exata desta máquina no gestor
        CheckpointManager.checkpoint.AtualizarCheckpoint(transform.position);

        //muda a cor da caixa para o tom claro da paleta Nyx8 para dar feedback imediato
        if (sprite != null)
            sprite.color = corAtiva;

        if (somBaterPonto != null)
            somBaterPonto.Play();
    }
}