using UnityEngine;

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

    [Header("Jogador")]
    [SerializeField] private PlayerHealth jogadorVida;

    private int pelucheEscolhido;

    void Start()
    {
        //se o nível foi recarregado (game over), não pede a escolha outra vez
        if (SessaoJogo.temEquipa)
        {
            if (painelMenu != null) 
                painelMenu.SetActive(false);

            //jogadorVida.IniciarEquipa(SessaoJogo.equipa);
            return;
        }

        //pausa o jogo no início para o jogador escolher com calma
        EstadoJogo.Bloquear();

        if (painelMenu != null)
            painelMenu.SetActive(true);
    }

    //ligar ao OnClick de cada peluche do menu
    public void SelecionarPeluche(int id)
    {
        if (id >= 0 && id < peluches.Length)
            pelucheEscolhido = id;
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
