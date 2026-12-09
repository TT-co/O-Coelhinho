using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuInicial : MonoBehaviour
{
    [SerializeField] private string cenaInicial = "Nivel2 1";
    [SerializeField] private Button[] botoes; // Ordem no ecrã: btnPlay, btnContinue, btnExit
    [SerializeField] private Button botaoContinuar;

    [Header("Cores do Texto")]
    [SerializeField] private Color corSelecionado = new Color32(0xF6, 0xD6, 0xBD, 255); // #f6d6bd
    [SerializeField] private Color corNormal = new Color32(0x4E, 0x49, 0x5F, 255);     // #4e495f
    [SerializeField] private Color corDesativado = new Color32(0x4E, 0x49, 0x5F, 100);  // #4e495f

    private int indiceAtual = 0;

    void Start()
    {
        if (botaoContinuar != null)
            botaoContinuar.interactable = GuardarJogo.ExisteSave();

        // Garante que começa num botão ativo
        if (botoes.Length > 0 && !botoes[indiceAtual].interactable)
            MoverSelecao(1);
        else
            AtualizarVisual();
    }

    void Update()
    {
        if (botoes == null || botoes.Length == 0) 
            return;

        if (Input.GetKeyDown(KeyCode.UpArrow))
            MoverSelecao(-1);
        else if (Input.GetKeyDown(KeyCode.DownArrow))
            MoverSelecao(1);
        else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
            botoes[indiceAtual].onClick.Invoke();
    }

    private void MoverSelecao(int passo)
    {
        int n = botoes.Length;

        for (int tentativas = 0; tentativas < n; tentativas++)
        {
            indiceAtual = (indiceAtual + passo + n) % n;
            if (botoes[indiceAtual].interactable)
                break;
        }

        AtualizarVisual();
    }

    private void AtualizarVisual()
    {
        for (int i = 0; i < botoes.Length; i++)
        {
            Button btn = botoes[i];
            if (btn == null) continue;

            bool selecionado = (i == indiceAtual);

            Text txt = btn.GetComponentInChildren<Text>();
            if (txt != null)
            {
                if (!btn.interactable)
                    txt.color = corDesativado;
                else
                    txt.color = selecionado ? corSelecionado : corNormal;
            }

            //vai buscar a Image da agulha (filha do botão, ignorando a Image do próprio botão)
            Image[] imagens = btn.GetComponentsInChildren<Image>(true);
            for (int j = 0; j < imagens.Length; j++)
            {
                if (imagens[j].gameObject != btn.gameObject)
                    imagens[j].gameObject.SetActive(selecionado);
            }
        }
    }

    public void Continuar()
    {
        if (!GuardarJogo.ExisteSave()) 
            return;
            
        SceneManager.LoadScene(GuardarJogo.ObterCenaGuardada(cenaInicial));
    }

    public void NovoJogo()
    {
        GuardarJogo.ApagarSave();
        SceneManager.LoadScene(cenaInicial);
    }

    public void Sair()
    {
        Application.Quit();
    }
}