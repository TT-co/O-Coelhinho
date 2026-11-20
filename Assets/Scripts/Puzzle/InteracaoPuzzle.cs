using UnityEngine;
using UnityEngine.Events;

public class InteracaoPuzzle : MonoBehaviour
{
    [Header("Configuração")]
    public string mensagemInteracao = "Pressiona 'E' para interagir";
    public UnityEvent aoResolverPuzzle; //TO DO: decidir o que acontece quando o puzzle é concluído (abrir porta, soltar chave, etc.)
    
    private bool puzzleResolvido = false;
    private bool jogadorNaArea = false;

    void Update()
    {
        if (jogadorNaArea && !puzzleResolvido && Input.GetKeyDown(KeyCode.E))
            AbrirInterfacePuzzle();
    }


    public void ConcluirPuzzle()
    {
        if (puzzleResolvido) return;
        
        puzzleResolvido = true;
        //aoResolverPuzzle?.Invoke(); //dispara o evento configurado no Inspetor
        Debug.Log("Puzzle resolvido com sucesso!");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) jogadorNaArea = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) jogadorNaArea = false;
    }

    protected virtual void AbrirInterfacePuzzle()
    {
        /*//pausa o tempo do jogo (congela inimigos, movimento do jogador e físicas baseadas em tempo)
        Time.timeScale = 0f;
        
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;*/
    }
}