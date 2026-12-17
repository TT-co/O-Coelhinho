using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuPausa : MonoBehaviour
{
    [SerializeField] private GameObject painelPausa;
    [SerializeField] private GameObject[] paineisBloqueadores;
    [SerializeField] private Button[] botoes;
    [SerializeField] private string nomeCenaMenu = "Menu Inicial";


    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somMover;
    [SerializeField] private AudioClip somConfirmar;


    [SerializeField] private Color corSelecionado = new Color32(0xF6, 0xD6, 0xBD, 255); // #f6d6bd
    [SerializeField] private Color corNormal = new Color32(0x81, 0x62, 0x71, 255);    // #816271
    [SerializeField] private Color corDesativado = new Color32(0x4E, 0x49, 0x5F, 100);  // #4e495f

    private bool estaPausado;
    private int idxAtual = 0;
    private int ultimoFrameBloqueado = -10;

    void Start()
    {
        estaPausado = false;
        Time.timeScale = 1f;
        audioSource ??= GetComponent<AudioSource>();

        if (painelPausa != null)
        {
            painelPausa.SetActive(false);

            //garante que o Canvas do menu de pausa fica sempre por cima de outros Canvas
            Canvas canvasPausa = painelPausa.GetComponentInParent<Canvas>();
            if (canvasPausa != null)
            {
                canvasPausa.overrideSorting = true;
                if (canvasPausa.sortingOrder < 200)
                    canvasPausa.sortingOrder = 200;
            }
        }
    }

    void LateUpdate()
    {
        if (!estaPausado && ExistePainelAberto())
            ultimoFrameBloqueado = Time.frameCount;
    }

    void Update()
    {
        if (!estaPausado && ExistePainelAberto())
            ultimoFrameBloqueado = Time.frameCount;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (estaPausado)
            {
                Retomar();
                return;
            }

            // Bloqueia se um painel está aberto AGORA ou se acabou de fechar neste frame / frame anterior
            if (ExistePainelAberto() || Time.frameCount - ultimoFrameBloqueado <= 1)
                return;

            Pausar();
            return;
        }

        if (!estaPausado || botoes == null || botoes.Length == 0)
            return;

        if (Input.GetKeyDown(KeyCode.UpArrow))
            MoverSelecao(-1);
        else if (Input.GetKeyDown(KeyCode.DownArrow))
            MoverSelecao(1);
        else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            if (botoes[idxAtual] != null && botoes[idxAtual].interactable)
            {
                TocarSom(somConfirmar);
                botoes[idxAtual].onClick.Invoke();
            }
        }
    }

    private bool ExistePainelAberto()
    {
        if (paineisBloqueadores != null)
        {
            for (int i = 0; i < paineisBloqueadores.Length; i++)
            {
                GameObject painel = paineisBloqueadores[i];
                if (painel != null && painel.activeInHierarchy)
                    return true;
            }
        }

        return false;
    }

    public void Pausar()
    {
        if (ExistePainelAberto())
            return;

        estaPausado = true;
        Time.timeScale = 0f;
        idxAtual = 0;

        if (painelPausa != null)
            painelPausa.SetActive(true);

        if (botoes != null && botoes.Length > 0)
        {
            if (botoes[idxAtual] == null || !botoes[idxAtual].interactable)
                MoverSelecao(1, tocarSom: false);
            else
                AtualizarVisual(tocarSom: false);
        }
    }

    public void Retomar()
    {
        estaPausado = false;
        Time.timeScale = 1f;

        if (painelPausa != null)
            painelPausa.SetActive(false);
    }

    private void MoverSelecao(int passo, bool tocarSom = true)
    {
        if (botoes == null || botoes.Length == 0)
            return;

        int n = botoes.Length;
        int idxAnterior = idxAtual;

        for (int tentativas = 0; tentativas < n; tentativas++)
        {
            idxAtual = (idxAtual + passo + n) % n;
            if (botoes[idxAtual] != null && botoes[idxAtual].interactable)
                break;
        }

        AtualizarVisual(tocarSom && idxAtual != idxAnterior);
    }

    private void AtualizarVisual(bool tocarSom)
    {
        if (tocarSom)
            TocarSom(somMover);

        if (botoes == null)
            return;

        for (int i = 0; i < botoes.Length; i++)
        {
            Button btn = botoes[i];
            if (btn == null)
                continue;

            bool selecionado = (i == idxAtual);

            Text txt = btn.GetComponentInChildren<Text>();
            if (txt != null)
            {
                if (!btn.interactable)
                    txt.color = corDesativado;
                else
                    txt.color = selecionado ? corSelecionado : corNormal;
            }

            Image[] imagens = btn.GetComponentsInChildren<Image>(true);
            for (int j = 0; j < imagens.Length; j++)
            {
                if (imagens[j].gameObject != btn.gameObject)
                    imagens[j].gameObject.SetActive(selecionado);
            }
        }
    }

    private void TocarSom(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }

    public void IrParaMenuInicial()
    {
        Time.timeScale = 1f;
        estaPausado = false;
        EstadoJogo.Libertar();

        if (CheckpointManager.checkpoint != null)
            Destroy(CheckpointManager.checkpoint.gameObject);

        SceneManager.LoadScene(nomeCenaMenu);
    }

    public void SairDoJogo()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}