using UnityEngine;

public class PuzzleFrequencia : InteracaoPuzzle
{
    public GameObject painelUI;
    private float frequenciaAtual = 0f;
    private float frequenciaAlvo = 50f;

    protected override void AbrirInterfacePuzzle()
    {
        if (painelUI != null) 
            painelUI.SetActive(true);
    }

    void Update()
    {
        if (painelUI != null && painelUI.activeSelf)
        {
            //exemplo de controlo por input
            if (Input.GetKey(KeyCode.LeftArrow)) 
                frequenciaAtual -= Time.deltaTime * 20f;

            if (Input.GetKey(KeyCode.RightArrow)) 
                frequenciaAtual += Time.deltaTime * 20f;

            if (Input.GetKeyDown(KeyCode.Return)) //Enter para confirmar
            {
                if (Mathf.Abs(frequenciaAtual - frequenciaAlvo) < 5f)
                {
                    painelUI.SetActive(false);
                    ConcluirPuzzle();
                }
            }
        }
    }
}