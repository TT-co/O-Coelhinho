using UnityEngine;

public class MaquinaPonto : MonoBehaviour
{
    private static readonly Color corInativa = new Color(0.506f, 0.384f, 0.443f); // #816271 (Nyx8)
    private static readonly Color corAtiva = new Color(0.965f, 0.839f, 0.741f);   // #f6d6bd (Nyx8)

    [SerializeField] private AudioSource somBaterPonto;

    private SpriteRenderer sprite;
    private bool ativado;

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();

        if (somBaterPonto == null)
            TryGetComponent(out somBaterPonto);

        if (sprite != null)
            sprite.color = corInativa;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (ativado || !other.CompareTag("Player")) 
            return;

        ativado = true;

        if (CheckpointManager.checkpoint != null)
            CheckpointManager.checkpoint.AtualizarCheckpoint(transform.position);

        //feedback imediato
        if (sprite != null)
            sprite.color = corAtiva;

        if (somBaterPonto != null)
            somBaterPonto.Play();
    }
}
