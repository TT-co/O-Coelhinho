using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PuzzleMemoria : InteracaoPuzzle
{
    [Header("Minijogo")]
    private Button[] botoesCores;
    public int passosPorSequencia = 4;
    public int sequenciasNecessarias = 3;

    [SerializeField] private Image barraEnergia;
    [SerializeField] private Sprite[] barrasEnergia;

    private Color[] coresOriginais;
    private readonly List<int> sequenciaCorreta = new List<int>();
    private readonly List<int> sequenciaJogador = new List<int>();
    private bool aMostrarSequencia = false;
    private int idxVitorias = 0;

    [SerializeField] private AudioClip somBtn;



    protected override void AoAbrir()
    {
        if (painelUI == null) 
            return;

        botoesCores = painelUI.GetComponentsInChildren<Button>(true);

        //guarda as cores originais uma só vez, para as conseguir repor sempre
        if (coresOriginais == null || coresOriginais.Length != botoesCores.Length)
        {
            coresOriginais = new Color[botoesCores.Length];
            for (int i = 0; i < botoesCores.Length; i++)
                coresOriginais[i] = botoesCores[i].image.color;
        }

        GerarSequencia();
        StartCoroutine(MostrarSequencia());
    }

    protected override void AoFechar()
    {
        //se o jogador desistir a meio, pára tudo e repõe o estado visual
        StopAllCoroutines();
        aMostrarSequencia = false;
        RestaurarCores();
    }

    void GerarSequencia()
    {
        sequenciaCorreta.Clear();

        for (int i = 0; i < passosPorSequencia; i++)
            sequenciaCorreta.Add(Random.Range(0, botoesCores.Length));
    }

    public void TentarJogarBotao(int idxBotao)
    {
        if (aMostrarSequencia) 
            return;

        int posicao = sequenciaJogador.Count;
        sequenciaJogador.Add(idxBotao);

        if (idxBotao != sequenciaCorreta[posicao])
        {
            StartCoroutine(FeedbackErro());
            return;
        }

        //ainda faltam passos nesta sequência
        if (sequenciaJogador.Count < sequenciaCorreta.Count) 
            return;

        idxVitorias++;
        barraEnergia.sprite = barrasEnergia[idxVitorias];
        TocarSom(somVitoria);

        if (idxVitorias >= sequenciasNecessarias)
            StartCoroutine(FinalizarComSucesso());
        else
        {
            GerarSequencia();
            StartCoroutine(MostrarSequencia());
        }
    }

    IEnumerator MostrarSequencia()
    {
        aMostrarSequencia = true;
        sequenciaJogador.Clear();

        yield return new WaitForSecondsRealtime(0.5f);

        foreach (int index in sequenciaCorreta)
        {
            TocarSom(somBtn);
            botoesCores[index].image.color = Color.white;
            yield return new WaitForSecondsRealtime(0.6f);

            botoesCores[index].image.color = coresOriginais[index];
            yield return new WaitForSecondsRealtime(0.3f);
        }

        aMostrarSequencia = false;
    }

    IEnumerator FeedbackErro()
    {
        TocarSom(somErro);
        idxVitorias = 0;
        barraEnergia.sprite = barrasEnergia[0];

        for (int i = 0; i < 6; i++)
        {
            Color cor = (i % 2 == 0) ? Color.red : Color.white;

            foreach (var btn in botoesCores)
                if (btn != null && btn.image != null) btn.image.color = cor;

            yield return new WaitForSecondsRealtime(0.07f);
        }

        RestaurarCores();

        //volta a mostrar a mesma sequência, mas a contagem de sequências certas recomeça do zero
        yield return MostrarSequencia();
    }

    IEnumerator FinalizarComSucesso()
    {
        TocarSom(somVitoria);
        yield return new WaitForSecondsRealtime(0.5f);

        ConcluirPuzzle(); //fecha o painel, liberta o jogador e dispara o UnityEvent
    }

    void RestaurarCores()
    {
        if (botoesCores == null || coresOriginais == null) 
            return;

        for (int i = 0; i < botoesCores.Length && i < coresOriginais.Length; i++)
            if (botoesCores[i] != null && botoesCores[i].image != null)
                botoesCores[i].image.color = coresOriginais[i];
    }
}