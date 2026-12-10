using UnityEngine;

public class PuzzlePortas : InteracaoPuzzle
{
    [SerializeField] private GameObject[] estrofes;

    [SerializeField] private int salaAtual = 0; // 0 = Estrofe 1, 1 = Estrofe 2, 2 = Estrofe 3

    protected override void AoAbrir()
    {
        AtualizarEstrofe();
    }

    protected override void AoFechar()
    {
        EsconderEstrofes();
    }

    private void AtualizarEstrofe()
    {
        if (estrofes == null)
            return;

        for (int i = 0; i < estrofes.Length; i++)
        {
            if (estrofes[i] != null)
                estrofes[i].SetActive(i == salaAtual);
        }
    }

    private void EsconderEstrofes()
    {
        if (estrofes == null)
            return;

        for (int i = 0; i < estrofes.Length; i++)
        {
            estrofes[i]?.SetActive(false);
        }
    }
}