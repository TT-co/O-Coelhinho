using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PuzzleMemoria : InteracaoPuzzle
{
    [Header("UI do Minijogo")]
    public GameObject painelUI; 
    public Button[] botoesCores; // Os botões coloridos do painel

    private List<int> sequenciaCorreta = new List<int>();
    private List<int> sequenciaJogador = new List<int>();
    private bool aMostrarSequencia = false;

    protected override void AbrirInterfacePuzzle()
    {
        if (painelUI != null)
        {
            painelUI.SetActive(true);
            IniciarNovoJogo();
        }
    }

    void IniciarNovoJogo()
    {
        Debug.Log("A iniciar...");
        sequenciaCorreta.Clear();
        sequenciaJogador.Clear();

        // Gera uma sequência aleatória de 4 passos usando os botões disponíveis
        for (int i = 0; i < 4; i++)
        {
            int randomIndex = Random.Range(0, botoesCores.Length);
            sequenciaCorreta.Add(randomIndex);
        }

        // Começa a mostrar a sequência ao jogador
        StartCoroutine(MostrarSequenciaRoutine());
    }

    IEnumerator MostrarSequenciaRoutine()
    {
        Debug.Log("a mostrar...");

        aMostrarSequencia = true;
        yield return new WaitForSeconds(0.5f);

        foreach (int index in sequenciaCorreta)
        {
            // Acende o botão correspondente (ex: muda a cor temporariamente)
            Button btn = botoesCores[index];
            Color corOriginal = btn.image.color;
            btn.image.color = Color.white; // Fica branco a "acender"

            yield return new WaitForSeconds(0.6f); // Tempo que fica aceso
            btn.image.color = corOriginal;

            yield return new WaitForSeconds(0.3f); // Pausa entre luzes
        }

        aMostrarSequencia = false; // Jogador já pode jogar
    }

    // Esta função deve ser ligada ao evento "On Click" de cada botão no Inspetor (passando o índice respetivo: 0, 1, 2...)
    public void TentarJogarBotao(int indexBotao)
    {
        if (aMostrarSequencia) return; // Ignora cliques enquanto o jogo está a mostrar a sequência

        sequenciaJogador.Add(indexBotao);

        // Verifica se o jogador se enganou na tecla atual
        int indiceAtual = sequenciaJogador.Count - 1;
        if (sequenciaJogador[indiceAtual] != sequenciaCorreta[indiceAtual])
        {
            Debug.Log("Errado! A reiniciar sequência...");
            sequenciaJogador.Clear();
            StartCoroutine(MostrarSequenciaRoutine()); // Reinicia se falhar
            return;
        }

        // Se chegou ao fim da sequência e acertou tudo
        if (sequenciaJogador.Count == sequenciaCorreta.Count)
        {
            Debug.Log("Sequência correta!");
            StartCoroutine(FinalizarComSucesso());
        }
    }

    IEnumerator FinalizarComSucesso()
    {
        yield return new WaitForSeconds(0.5f);
        if (painelUI != null) painelUI.SetActive(false);
        ConcluirPuzzle(); // Liberta a chave ou abre a porta configurada no UnityEvent!
    }
}