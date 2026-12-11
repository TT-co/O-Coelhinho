using UnityEngine;
using UnityEngine.Events;

public class PainelEletrico : MonoBehaviour, IInteragivel
{
    [SerializeField] private ValvulaPressao valvulaA;
    [SerializeField] private ValvulaPressao valvulaB;


    [SerializeField] private SpriteRenderer luzValvulaA;
    [SerializeField] private SpriteRenderer luzValvulaB;
    [SerializeField] private SpriteRenderer alavancaVisual;
    [SerializeField] private Sprite spriteAlavancaBaixo;


    [SerializeField] private Color corLigada = new Color32(0xF6, 0xD6, 0xBD, 255); // #f6d6bd
    [SerializeField] private Color corDesligada = new Color32(0x4E, 0x49, 0x5F, 255); // #4e495f


    public UnityEvent aoRestaurarEnergia;

    private bool energiaRestaurada;

    public bool PodeInteragir => !energiaRestaurada;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip som;


    void Start()
    {
        AtualizarIndicadores();
    }

    public void Interagir(GameObject player)
    {
        if (energiaRestaurada)
        {
            InteracaoUI.Instance?.MostrarDica("Parece que a energia voltou.", 3.5f);
            return;
        }

        bool aOk = valvulaA != null && valvulaA.EstaNoAlvo;
        bool bOk = valvulaB != null && valvulaB.EstaNoAlvo;

        if (!aOk || !bOk)
        {
            InteracaoUI.Instance?.MostrarDica("A pressão não está equilibrada, deve ser por isso que a energia está a falhar...", 3.5f);
            AtualizarIndicadores();
            return;
        }

        energiaRestaurada = true;
        TocarSom(som);
        //EfeitoFalhaEnergia.DesativarVignette();

        if (alavancaVisual != null && spriteAlavancaBaixo != null)
            alavancaVisual.sprite = spriteAlavancaBaixo;

        AtualizarIndicadores();
        aoRestaurarEnergia?.Invoke();
    }

    public void AtualizarIndicadores()
    {
        bool aOk = valvulaA != null && valvulaA.EstaNoAlvo;
        bool bOk = valvulaB != null && valvulaB.EstaNoAlvo;

        if (luzValvulaA != null)
            luzValvulaA.color = aOk ? corLigada : corDesligada;

        if (luzValvulaB != null)
            luzValvulaB.color = bOk ? corLigada : corDesligada;
    }

    public void TocarSom(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}