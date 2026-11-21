using UnityEngine;

public class PuzzleFrequencia : InteracaoPuzzle
{
    [Header("Frequência")]
    public float frequenciaAlvo = 50f;
    public float tolerancia = 5f;
    public float velocidade = 20f;
    public float minimo = 0f;
    public float maximo = 100f;

    private float frequenciaAtual;

    protected override void AoAbrir()
    {
        frequenciaAtual = minimo;
    }

    //chamado pela classe base enquanto o painel está aberto (sem Update próprio!)
    protected override void AtualizarPuzzle()
    {
        float direcao = 0f;
        if (Input.GetKey(KeyCode.LeftArrow)) direcao -= 1f;
        if (Input.GetKey(KeyCode.RightArrow)) direcao += 1f;

        //unscaledDeltaTime porque o jogo está em pausa (timeScale = 0) durante o puzzle
        frequenciaAtual = Mathf.Clamp(frequenciaAtual + direcao * velocidade * Time.unscaledDeltaTime, minimo, maximo);

        //Enter para confirmar
        if (Input.GetKeyDown(KeyCode.Return) && Mathf.Abs(frequenciaAtual - frequenciaAlvo) < tolerancia)
            ConcluirPuzzle();
    }
}
