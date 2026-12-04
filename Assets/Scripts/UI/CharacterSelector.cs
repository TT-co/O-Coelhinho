using UnityEngine;
using UnityEngine.UI;

/*
Menu de escolha do peluche inicial. Só decide a ORDEM da equipa e entrega-a ao PlayerHealth
A ordem de jogo é: o escolhido, depois o anterior da lista (circular), e assim sucessivamente
*/
public class CharacterSelector : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject painelMenu;

    [Header("Peluches")]
    [SerializeField] private Peluche[] peluches;
    [SerializeField] private Transform[] visuais; // 3 objetos na mesma ordem de 'peluches'

    [Header("Posições na Bancada")]
    [SerializeField] private Transform esquerda;
    [SerializeField] private Transform centro;
    [SerializeField] private Transform direita;

    [Header("Jogador")]
    [SerializeField] private PlayerHealth jogadorVida;

    [SerializeField] private Animator animator;

    private int pelucheEscolhido;

    void Start()
    {
        //se o nível foi recarregado (game over), não pede a escolha outra vez
        if (SessaoJogo.temEquipa)
        {
            if (painelMenu != null) 
                painelMenu.SetActive(false);

            return;
        }

        //pausa o jogo no início para o jogador escolher com calma
        EstadoJogo.Bloquear();

        if (painelMenu != null)
            painelMenu.SetActive(true);

        AtualizarVisual();
    }

    void Update()
    {
        if (painelMenu == null || !painelMenu.activeSelf || peluches.Length == 0)
            return;

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            pelucheEscolhido = (pelucheEscolhido - 1 + peluches.Length) % peluches.Length;
            AtualizarVisual();
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            pelucheEscolhido = (pelucheEscolhido + 1) % peluches.Length;
            AtualizarVisual();
        }
        else if (Input.GetKeyDown(KeyCode.Return))
        {
            IniciarJogo();
        }
    }

    //ligar ao OnClick de cada peluche do menu
    public void SelecionarPeluche(int id)
    {
        if (id >= 0 && id < peluches.Length)
            pelucheEscolhido = id;
    }

    private void AtualizarVisual()
    {
        Transform[] posicoes = { centro, direita, esquerda };

        for (int i = 0; i < visuais.Length; i++)
        {
            if (visuais[i] == null) 
                continue;

            int slot = (i - pelucheEscolhido + visuais.Length) % visuais.Length;
            visuais[i].position = posicoes[slot].position;
            visuais[i].localScale = (slot == 0) ? Vector3.one * 1.2f : Vector3.one * 0.85f;

            if (slot == 0) {
                visuais[i].SetAsLastSibling();
                animator = visuais[i].GetComponent<Animator>();
                Debug.Log(animator);
                animator.SetBool("isAttacking", true);
            }

            Image img = visuais[i].GetComponent<Image>();
            if (img != null)
                img.color = (slot == 0) ? Color.white : new Color(0.5f, 0.5f, 0.5f, 1f);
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

        //SessaoJogo.equipa = ordem;
        jogadorVida.IniciarEquipa(ordem);

        if (painelMenu != null) 
            painelMenu.SetActive(false);
            
        EstadoJogo.Libertar();
    }
}
