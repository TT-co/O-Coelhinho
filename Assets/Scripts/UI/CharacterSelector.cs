using UnityEngine;
using UnityEngine.UI;

/*
Menu de escolha do peluche inicial. Só decide a ORDEM da equipa e entrega-a ao PlayerHealth
A ordem de jogo é: o escolhido, depois o anterior da lista (circular), e assim sucessivamente
*/
public class CharacterSelector : MonoBehaviour
{
    [SerializeField] private GameObject painelMenu;

    [SerializeField] private Peluche[] peluches;
    [SerializeField] private Transform[] visuais; // 3 objetos na mesma ordem de 'peluches'
    [SerializeField] private Animator animator;


    [Header("Posições na Bancada")]
    [SerializeField] private Transform esquerda;
    [SerializeField] private Transform centro;
    [SerializeField] private Transform direita;


    [Header("Movimento Circular")]
    [SerializeField] private float velocidadeTransicao = 8f;
    [SerializeField] private float arcoVerticalExtra = 10f; // curvatura vertical na passagem (em unidades UI/mundo)
    [SerializeField] private float escalaDestaque = 1.2f;
    [SerializeField] private float escalaLateral = 0.85f;

    [SerializeField] private PlayerHealth jogadorVida;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somMover;
    [SerializeField] private AudioClip somConfirmar; 

    private int pelucheEscolhido;
    private int ultimoDestaque = -1;

    void Start()
    {
        //se o nível foi recarregado (game over), não pede a escolha outra vez
        if (SessaoJogo.temEquipa)
        {
            painelMenu?.SetActive(false);

            return;
        }

        //pausa o jogo no início para o jogador escolher com calma
        EstadoJogo.Bloquear();

        painelMenu?.SetActive(true);

        AtualizarVisual(instantaneo: true);
    }

    void Update()
    {
        if (painelMenu == null || !painelMenu.activeSelf || peluches.Length == 0)
            return;

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            TocarSom(somMover);
            pelucheEscolhido = (pelucheEscolhido - 1 + peluches.Length) % peluches.Length;
            AtualizarVisual();
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            TocarSom(somMover);
            pelucheEscolhido = (pelucheEscolhido + 1) % peluches.Length;
            AtualizarVisual();
        }
        else if (Input.GetKeyDown(KeyCode.Return))
        {
            TocarSom(somConfirmar);
            IniciarJogo();
        }

        AnimarVisuais();
    }

    //ligar ao OnClick de cada peluche do menu
    public void SelecionarPeluche(int id)
    {
        if (id >= 0 && id < peluches.Length)
            pelucheEscolhido = id;
    }

    private void AtualizarVisual(bool instantaneo = false)
    {
        Transform[] posicoes = { centro, direita, esquerda };

        for (int i = 0; i < visuais.Length; i++)
        {
            if (visuais[i] == null) 
                continue;

            int slot = (i - pelucheEscolhido + visuais.Length) % visuais.Length;
            Vector3 destino = posicoes[slot % posicoes.Length].position;

            if (instantaneo)
                visuais[i].position = destino;

            float escalaAlvo = (slot == 0) ? escalaDestaque : escalaLateral;
            visuais[i].localScale = instantaneo
                ? Vector3.one * escalaAlvo
                : Vector3.Lerp(visuais[i].localScale, Vector3.one * escalaAlvo, Time.unscaledDeltaTime * velocidadeTransicao);

            if (slot == 0) {
                visuais[i].SetAsLastSibling();

                animator.runtimeAnimatorController = peluches[i].animacoes;
                animator.SetTrigger("attack");
                ultimoDestaque = i;
            }

            Image img = visuais[i].GetComponent<Image>();
            if (img != null)
                img.color = (slot == 0) ? Color.white : new Color(0.5f, 0.5f, 0.5f, 1f);
        }
    }

    private void AnimarVisuais()
    {
        Transform[] posicoes = { centro, direita, esquerda };

        for (int i = 0; i < visuais.Length; i++)
        {
            if (visuais[i] == null || posicoes.Length == 0)
                continue;

            int slot = (i - pelucheEscolhido + visuais.Length) % visuais.Length;
            Vector3 destino = posicoes[slot % posicoes.Length].position;

            Vector3 atual = visuais[i].position;
            float distancia = Vector3.Distance(atual, destino);
            float t = Time.unscaledDeltaTime * velocidadeTransicao;

            Vector3 proxima = Vector3.Lerp(atual, destino, t);
            if (distancia > 0.5f)
            {
                float elevacao = (slot == 0 ? 1f : -0.65f) * arcoVerticalExtra * Mathf.Clamp01(distancia / 150f) * t * 4f;
                proxima.y += elevacao;
            }

            visuais[i].position = proxima;

            float escalaAlvo = (slot == 0) ? escalaDestaque : escalaLateral;
            visuais[i].localScale = Vector3.Lerp(visuais[i].localScale, Vector3.one * escalaAlvo, t);

            Image img = visuais[i].GetComponent<Image>();
            if (img != null)
            {
                Color corAlvo = (slot == 0) ? Color.white : new Color(0.5f, 0.5f, 0.5f, 1f);
                img.color = Color.Lerp(img.color, corAlvo, t);
            }
        }
    }

    //ligar ao botão "Iniciar"
    public void IniciarJogo()
    {
        if (peluches == null || peluches.Length == 0) 
            return;

        int n = peluches.Length;
        Peluche[] ordem = new Peluche[n];

        for (int k = 0; k < n; k++)
            ordem[k] = peluches[(pelucheEscolhido - k + n) % n];

        GuardarJogo.GuardarEscolha(pelucheEscolhido); //SAVE
        jogadorVida.IniciarEquipa(ordem);

        painelMenu?.SetActive(false);
            
        EstadoJogo.Libertar();
    }

    private void TocarSom(AudioClip clip)
    {
        Debug.Log("A tentar tocar" + audioSource);
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}
