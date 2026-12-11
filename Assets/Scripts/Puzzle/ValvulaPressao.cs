using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class ValvulaPressao : MonoBehaviour, IInteragivel
{
    [SerializeField] private PainelEletrico painel;
    [SerializeField] private Transform roda;
    [SerializeField] private ItemData chave;

 
    [SerializeField] private int numEstados = 3;
    [SerializeField] private int estadoInicial = 0;
    [SerializeField] private int estadoAlvo = 1;
    [SerializeField] private float angRotacao = 45f;


    public UnityEvent aoRodar;

    private int estadoAtual;
    private bool aRodar;

    public int EstadoAtual => estadoAtual;
    public bool EstaNoAlvo => !aRodar && estadoAtual == estadoAlvo;
    public bool PodeInteragir => !aRodar;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip som;

    void Start()
    {
        estadoAtual = Mathf.Clamp(estadoInicial, 0, Mathf.Max(1, numEstados) - 1);
        AplicarVisual();
        painel?.AtualizarIndicadores();
    }

   public void Interagir(GameObject player)
    {
        if (aRodar)
            return;


        if (!player.TryGetComponent(out Inventario inventario) || !inventario.TemItem(chave))
        {
            InteracaoUI.Instance?.MostrarDica("Não consigo rodar isto sozinho, está encravado...", 3.5f);
            return;
        }
        

        StartCoroutine(RodarValvula());
    }

    private IEnumerator RodarValvula()
    {
        aRodar = true;
        EstadoJogo.BloquearApenasInput();
        TocarSom(som);

        estadoAtual = (estadoAtual + 1) % Mathf.Max(1, numEstados);

        Transform alvo = roda != null ? roda : transform;
        float angInicio = alvo.localEulerAngles.z;
        float angFim = -estadoAtual * angRotacao;
        float tempo = 0f;

        while (tempo < 1.5f)
        {
            tempo += Time.deltaTime;
            float ang = Mathf.LerpAngle(angInicio, angFim, tempo / 1.5f);
            alvo.localRotation = Quaternion.Euler(0f, 0f, ang);
            yield return null;
        }

        AplicarVisual();
        aRodar = false;
        EstadoJogo.Libertar();

        aoRodar?.Invoke();
        painel?.AtualizarIndicadores();
    }

    private void AplicarVisual()
    {
        Transform alvo = roda != null ? roda : transform;
        alvo.localRotation = Quaternion.Euler(0f, 0f, -estadoAtual * angRotacao);
    }

    public void TocarSom(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}