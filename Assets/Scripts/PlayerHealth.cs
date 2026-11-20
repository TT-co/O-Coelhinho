using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections; 

public class PlayerHealth : MonoBehaviour
{
    [Header("Sistema de Vidas (3 Corações)")]
    public int maxCoracoes = 3;
    private int coracoesAtuais;
    public int maxPeluches = 5;
    private int peluchesAtuais;

    [Header("UI - Corações")]
    public List<Image> coracoesUI; //lista com as imagens dos corações no Canvas
    public List<Image> peluchesUI; //lista com as imagens dos peluches no Canvas

    private float tempoImunidade = 1f;

    //troca de peluche
    private SpriteRenderer spriteRenderer;
    private bool aPiscar = false;

    void Start()
    {
        // Garante que se o jogador morrer antes do primeiro checkpoint, renasce no início do nível
        if (CheckpointManager.checkpoint != null)
        {
            CheckpointManager.checkpoint.DefinirPontoInicial(transform.position);
        }

        spriteRenderer = GetComponent<SpriteRenderer>();
        coracoesAtuais = maxCoracoes;
        peluchesAtuais = maxPeluches;
        AtualizarUI();
    }

    public void TomarDano()
    {
        if (aPiscar) return; // Se estiver imune/a piscar, ignora novo dano

        coracoesAtuais--;
        AtualizarUI();
        Debug.Log("Perdeste um coração! Corações restantes: " + coracoesAtuais);

        if (coracoesAtuais <= 0)
        {
            //perdeu todos os corações, perde um peluche!
            peluchesAtuais--;
            Debug.Log("Perdeste um peluche! Peluches restantes: " + peluchesAtuais);

            if (peluchesAtuais <= 0)
            {
                MorrerTotalmente();
                return;
            }
            else
            {
                //repõe os corações para o próximo peluche
                coracoesAtuais = maxCoracoes;
                AtualizarUI();

                //inicia o efeito de piscar e imunidade
                StartCoroutine(EfeitoPiscar());
            }
        }
    }

    void AtualizarUI()
    {
        //atualiza os corações
        for (int i = 0; i < coracoesUI.Count; i++)
        {
            if (coracoesUI[i] != null)
                coracoesUI[i].gameObject.SetActive(i < coracoesAtuais);
        }

        //atualiza os peluches
        for (int i = 0; i < peluchesUI.Count; i++)
        {
            if (peluchesUI[i] != null)
                peluchesUI[i].gameObject.SetActive(i < peluchesAtuais);

            if (CharacterSelector.Instance != null)
                CharacterSelector.Instance.MudarParaProximoPeluche(peluchesAtuais);
        }
    }

    IEnumerator EfeitoPiscar()
    {
        aPiscar = true;
        float tempoDecorrido = 0f;
        float duracaoPele = 0.2f; //velocidade do piscar

        while (tempoDecorrido < tempoImunidade)
        {
            //alterna a visibilidade do sprite para criar o efeito de piscar
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(duracaoPele);
            tempoDecorrido += duracaoPele;
        }

        //garante que o sprite fica visível no fim
        spriteRenderer.enabled = true;
        aPiscar = false;
    } 

    void MorrerTotalmente()
    {
        Debug.Log("Game Over! Todos os peluches esgotados.");
        if (CheckpointManager.checkpoint != null)
        {
            CheckpointManager.checkpoint.RespawnJogador(this.gameObject);
        }
        else 
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);

         //ativa o painel de Game Over, pausando o jogo
        /*if (painelGameOver != null) 
        {
            painelGameOver.SetActive(true);
            Time.timeScale = 0f;
        }*/
    }
}