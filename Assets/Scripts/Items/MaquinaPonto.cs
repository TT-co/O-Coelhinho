using UnityEngine;

public class MaquinaPonto : MonoBehaviour, IInteragivel
{
    [SerializeField] private Sprite spriteInativa;
    [SerializeField] private Sprite spriteAtiva;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip som;

    private SpriteRenderer sprite;
    private bool ativado;

    public bool PodeInteragir => true;

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();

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

        TocarSom(som);

        InteracaoUI.Instance.MostrarDica("Checkpoint ativado!");
    }

    public void TocarSom(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}
