using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class CharacterSelector : MonoBehaviour
{
    public static CharacterSelector Instance; //para aceder facilmente de qualquer script

    [Header("Referências de UI")]
    public GameObject painelMenu; 
    public Image[] slotsPeluches;

    [Header("Sprites")]
    public Sprite[] peluches;   

    [Header("Jogador")]
    public SpriteRenderer jogadorSpriteRenderer; 

    private int pelucheEscolhido = 0;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        //pausa o jogo no início para o jogador escolher com calma
        Time.timeScale = 0f;

        if (painelMenu != null) 
            painelMenu.SetActive(true);
    }


    public void SelecionarPeluche(int id)
    {
        pelucheEscolhido = id;
        Debug.Log("Peluche escolhido com índice: " + id);
    }


    //preenche os quadrados 1 a 4 de forma aleatória com os restantes peluches
    void AtualizarSlots()
    {
        if (peluches.Length == 0) 
            return;

        //atualiza imediatamente o quadrado 5 (o último slot) com o peluche que o jogador acabou de escolher
        slotsPeluches[4].gameObject.SetActive(true);
        slotsPeluches[4].sprite = peluches[pelucheEscolhido];

        //preenche os restantes slots indo para a esquerda na lista
        int idx = pelucheEscolhido;
        for (int i = 3; i >= 0; i--)
        {
            idx--;
            if (idx < 0) 
                idx = peluches.Length - 1; //dá a volta à lista

            if (i < slotsPeluches.Length)
            {
                slotsPeluches[i].sprite = peluches[idx];
                slotsPeluches[i].gameObject.SetActive(true);
            }
        }
    }

    public void MudarParaProximoPeluche(int idPeluchesRestantes)
    {
        // Exemplo: se peluchesRestantes for 4, mudas para o índice correspondente
        // Podes ajustar a lógica do índice conforme a ordem que tens na tua lista/array de sprites
        if (jogadorSpriteRenderer != null && idPeluchesRestantes >= 0 && idPeluchesRestantes < peluches.Length)
            jogadorSpriteRenderer.sprite = peluches[idPeluchesRestantes];
        
    }


   public void IniciarJogo()
    {
        AtualizarSlots();

        if (jogadorSpriteRenderer != null && peluches.Length > 0)
            jogadorSpriteRenderer.sprite = peluches[pelucheEscolhido];
        

        painelMenu.SetActive(false);
        Time.timeScale = 1f;
    }
}