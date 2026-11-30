using UnityEngine;

public class MaquinaPonto : MonoBehaviour
{
    [SerializeField] private Sprite spriteInativa;
    [SerializeField] private Sprite spriteAtiva;

    [SerializeField] private AudioSource somBaterPonto;

    private SpriteRenderer sprite;
    private bool ativado;

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();

        if (somBaterPonto == null)
            TryGetComponent(out somBaterPonto);

        if (sprite != null)
            sprite.sprite = spriteInativa;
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
            sprite.sprite = spriteAtiva;

        if (somBaterPonto != null)
            somBaterPonto.Play();
    }
}
