using UnityEngine;

public class MaquinaPonto : MonoBehaviour, IInteragivel
{
    [SerializeField] private Sprite spriteInativa;
    [SerializeField] private Sprite spriteAtiva;

    [SerializeField] private AudioSource somBaterPonto;

    private SpriteRenderer sprite;
    private bool ativado;

    public bool PodeInteragir => true;

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();

        if (somBaterPonto == null)
            TryGetComponent(out somBaterPonto);

        if (sprite != null)
            sprite.sprite = spriteInativa;
    }

    public void Interagir (GameObject player)
    {
        ativado = true;

        CheckpointManager.checkpoint?.AtualizarCheckpoint(transform.position);

        //feedback imediato
        if (sprite != null)
            sprite.sprite = spriteAtiva;

        somBaterPonto?.Play();

        InteracaoUI.Instance.MostrarDica("Checkpoint ativado!");
    }
}
