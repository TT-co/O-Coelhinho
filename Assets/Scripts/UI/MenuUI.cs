using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class MenuUI: MonoBehaviour
{
    [Header("Cenas")]
    [SerializeField] private string cenaIntro = "CenaIntro";
    [SerializeField] private string cenaInicial = "Nivel 1";
    [SerializeField] private string cenaMenu = "Menu Inicial";


    [SerializeField] private Button[] botoes;
    [SerializeField] private Button btnContinuar; // usado apenas no modo MenuInicial

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somMover;
    [SerializeField] private AudioClip somConfirmar; 


    [SerializeField] private Color corSelecionado = new Color32(0xF6, 0xD6, 0xBD, 255); // #f6d6bd
    [SerializeField] private Color corNormal = new Color32(0x81, 0x62, 0x71, 255);    // #816271
    [SerializeField] private Color corDesativado = new Color32(0x4E, 0x49, 0x5F, 100);  // #4e495f

    [SerializeField] private Peluche[] peluches;


    //Confirmar Novo Jogo
    [SerializeField] private GameObject painelNovoJogo;
    [SerializeField] private Button[] botoesPopup;

    private bool aNovoJogo;
    private int idxPopup = 0;

    //Créditos
    [SerializeField] private GameObject painelCreditos;
    [SerializeField] private Button btnVoltar;
    private bool emCreditos;

    //Carregamento
    [SerializeField] private GameObject painelCarregamento;
    [SerializeField] private RectTransform carregamento;
    private float velEngrenagem = 180f;
    private float tempoCarregamento = 0.35f;

    private int idxAtual = 0;


    void Start()
    {
        Time.timeScale = 1f;

        audioSource ??= GetComponent<AudioSource>();

        if (btnContinuar != null) {
            btnContinuar.interactable = GuardarJogo.ExisteSave();
            
            for (int i = 0; i < botoes.Length; i++)
            {
                Text txt = botoes[i].GetComponentInChildren<Text>();
                if (txt != null && txt.text.Trim() == "Jogo")
                {
                    txt.text = "Novo Jogo";
                    break;
                }
            }
        }

        if (botoes != null && botoes.Length > 0)
        {
            if (botoes[idxAtual] == null || !botoes[idxAtual].interactable)
                MoverSelecao(1);
            else
                AtualizarVisual();
        }
    }

    void Update()
    {
        if ((aNovoJogo || emCreditos) && Input.GetKeyDown(KeyCode.Escape))
        {
            Cancelar();
            return;
        }

        if (emCreditos)
        {
            if (Input.GetKeyDown(KeyCode.Return)) {
                Cancelar();
                return;
            }
        }


        Button[] lista = aNovoJogo ? botoesPopup : botoes;
        int idx = aNovoJogo ? idxPopup : idxAtual;

        if (lista == null || lista.Length == 0)
            return;

        if (Input.GetKeyDown(KeyCode.UpArrow) || (aNovoJogo && Input.GetKeyDown(KeyCode.LeftArrow)))
            MoverSelecao(-1);
        else if (Input.GetKeyDown(KeyCode.DownArrow) || (aNovoJogo && Input.GetKeyDown(KeyCode.RightArrow)))
            MoverSelecao(1);
        else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            if (lista[idx] != null && lista[idx].interactable)
            {
                TocarSom(somConfirmar);
                lista[idx].onClick.Invoke();
            }   
        }
    }

    private void MoverSelecao(int passo, bool tocarSom = true)
    {
        Button[] lista = aNovoJogo ? botoesPopup : botoes;
        if (lista == null || lista.Length == 0)
            return;

        int n = lista.Length;
        int idx = aNovoJogo ? idxPopup : idxAtual;
        int idxAnterior = idx;

        for (int tentativas = 0; tentativas < n; tentativas++)
        {
            idx = (idx + passo + n) % n;
            if (lista[idx] != null && lista[idx].interactable)
                break;
        }

        if (aNovoJogo)
            idxPopup = idx;
        else
            idxAtual = idx;

        if (tocarSom && idx != idxAnterior)
            TocarSom(somMover);

        AtualizarVisual();
    }

    private void TocarSom(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }

    private void AtualizarVisual()
    {
        Button[] lista = aNovoJogo ? botoesPopup : botoes;
        int idxSelecionado = aNovoJogo ? idxPopup : idxAtual;

        if (lista == null)
            return;

        for (int i = 0; i < lista.Length; i++)
        {
            Button btn = lista[i];
            if (btn == null)
                continue;

            bool selecionado = (i == idxSelecionado);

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

    // --- Ações para o Menu Inicial ---
    public void Continuar()
    {
        if (!GuardarJogo.ExisteSave()) 
            return;

        GuardarJogo.RestaurarSessao(peluches);
        LimparEstadoDeJogo();
        CarregarCena(GuardarJogo.ObterCenaParaContinuar(cenaInicial));
    }

    public void NovoJogo()
    {
        if (GuardarJogo.ExisteSave() && painelNovoJogo != null)
        {
            aNovoJogo = true;
            idxPopup = 0;
            painelNovoJogo.SetActive(true);

            AtualizarVisual();
            return;
        }

        ExecutarNovoJogo();
    }

    public void ConfirmarNovoJogo()
    {
        TocarSom(somConfirmar);
        aNovoJogo = false;

        painelNovoJogo?.SetActive(false);
        ExecutarNovoJogo();
    }

    public void Cancelar()
    {
        TocarSom(somConfirmar);
        aNovoJogo = false;
        emCreditos = false;

        painelNovoJogo?.SetActive(false);
        painelCreditos?.SetActive(false);
        AtualizarVisual();
    }

    private void ExecutarNovoJogo()
    {
        GuardarJogo.ApagarSave();
        LimparEstadoDeJogo();
        CarregarCena(cenaIntro);
    }

    public void Creditos()
    {
        emCreditos = true;
        painelCreditos?.SetActive(true);
        DestacarBotaoVoltar(true);
    }

    private void DestacarBotaoVoltar(bool selecionado)
    {
        if (btnVoltar == null)
            return;

        Text txt = btnVoltar.GetComponentInChildren<Text>();
        if (txt != null)
            txt.color = selecionado ? corSelecionado : corNormal;
    }

    public void Sair()
    {
        Application.Quit();
    }

    // --- Ações para o Game Over ---
    public void TentarNovamente()
    {
        if (GuardarJogo.ExisteSave()) 
            Continuar();
        else 
            NovoJogo();
    }

    public void VoltarMenu()
    {
        Time.timeScale = 1f;
        CarregarCena(cenaMenu);
    }

    void LimparEstadoDeJogo()
    {
        Time.timeScale = 1f;
        EstadoJogo.Libertar();

        //o CheckpointManager sobrevive entre cenas: sem isto, o checkpoint antigo ficava ativo
        if (CheckpointManager.checkpoint != null)
            Destroy(CheckpointManager.checkpoint.gameObject);
    }

    // --- Ações para o Carregamento ---
    private void CarregarCena(string nomeCena)
    {
        Time.timeScale = 1f;

        if (painelCarregamento == null)
        {
            SceneManager.LoadScene(nomeCena);
            return;
        }

        painelCarregamento.SetActive(true);
        StartCoroutine(RotinaCarregarCena(nomeCena));
    }

    IEnumerator RotinaCarregarCena(string nomeCena)
    {
        float tempoDecorrido = 0f;

        AsyncOperation operacao = SceneManager.LoadSceneAsync(nomeCena);
        operacao.allowSceneActivation = false;

        while (operacao.progress < 0.9f || tempoDecorrido < tempoCarregamento)
        {
            tempoDecorrido += Time.unscaledDeltaTime;

            carregamento?.Rotate(0f, 0f, -velEngrenagem * Time.unscaledDeltaTime);

            yield return null;
        }

        operacao.allowSceneActivation = true;
    }
}