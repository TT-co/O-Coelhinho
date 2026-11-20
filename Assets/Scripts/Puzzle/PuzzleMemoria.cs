using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PuzzleMemoria : InteracaoPuzzle
{
    [Header("UI do Minijogo")]
    public GameObject painelUI; 
    private Button[] botoesCores;

    private List<int> sequenciaCorreta = new List<int>();
    private List<int> sequenciaJogador = new List<int>();
    private bool aMostrarSequencia = false;
    private int idxVitorias = 0;

    protected override void AbrirInterfacePuzzle()
    {
        if (painelUI != null)
        {
            painelUI.SetActive(true);
            botoesCores = painelUI.GetComponentsInChildren<Button>(true);
            IniciarNovoJogo();
        }
    }

    void IniciarNovoJogo()
    {
        Debug.Log("A iniciar...");
        sequenciaCorreta.Clear();
        sequenciaJogador.Clear();

        //gera uma sequência aleatória de 4 passos usando os botões disponíveis
        for (int i = 0; i < 4; i++)
        {
            int randomIndex = Random.Range(0, botoesCores.Length);
            sequenciaCorreta.Add(randomIndex);
        }

        //começa a mostrar a sequência ao jogador
        StartCoroutine(MostrarSequenciaRoutine());
    }

    IEnumerator MostrarSequenciaRoutine()
    {
        Debug.Log("a mostrar...");

        aMostrarSequencia = true;
        yield return new WaitForSeconds(0.5f);

        foreach (int index in sequenciaCorreta)
        {
            //acende o botão correspondente (ex: muda a cor temporariamente)
            Button btn = botoesCores[index];
            Color corOriginal = btn.image.color;
            btn.image.color = Color.white;

            yield return new WaitForSeconds(0.6f);
            btn.image.color = corOriginal;

            yield return new WaitForSeconds(0.3f);
        }

        aMostrarSequencia = false;
    }

    public void TentarJogarBotao(int indexBotao)
    {
        if (aMostrarSequencia) return;

        sequenciaJogador.Add(indexBotao);

        //verifica se o jogador se enganou na tecla atual
        int indiceAtual = sequenciaJogador.Count - 1;
        if (sequenciaJogador[indiceAtual] != sequenciaCorreta[indiceAtual])
        {
            Debug.Log("Errado! A reiniciar sequência...");
            idxVitorias = 0;
            sequenciaJogador.Clear();
            StartCoroutine(FeedbackErro());
            return;
        }

        //se chegou ao fim da sequência e acertou tudo
        if (sequenciaJogador.Count == sequenciaCorreta.Count)
        {
            Debug.Log("Sequência correta!");
            idxVitorias++;

            IniciarNovoJogo();
            
            if(idxVitorias == 3)
                StartCoroutine(FinalizarComSucesso());
        }
    }

    IEnumerator FeedbackErro()
    {
        Color[] coresOriginais = new Color[botoesCores.Length];
        for (int i = 0; i < botoesCores.Length; i++)
            coresOriginais[i] = botoesCores[i].image.color;
        
        bool vermelho = false;
        for (int i = 0; i < 6; i++)
        {
            vermelho = !vermelho;
            foreach (var btn in botoesCores)
                if (btn && btn.image) btn.image.color = vermelho ? Color.red : Color.white;

            yield return new WaitForSecondsRealtime(0.07f);
        }

        for (int i = 0; i < botoesCores.Length; i++)
            botoesCores[i].image.color = coresOriginais[i];
  
        StartCoroutine(MostrarSequenciaRoutine());
    }

    IEnumerator FinalizarComSucesso()
    {
        Debug.Log("SUCESSO!!");
        yield return new WaitForSeconds(0.5f);

        if (painelUI != null) 
            painelUI.SetActive(false);
            
        ConcluirPuzzle(); //liberta a chave ou abre a porta configurada no UnityEvent!
    }
}