using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager checkpoint { get; private set; }

    private Vector3 ultimaPos;
    private bool checkpointAtivo;
    private string cenaCheckpoint;

    void Awake()
    {
        if (checkpoint != null && checkpoint != this)
        {
            Destroy(gameObject);
            return;
        }

        checkpoint = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += AoCarregarCena;
    }

    void OnDestroy()
    {
        if (checkpoint == this)
        {
            SceneManager.sceneLoaded -= AoCarregarCena;
            checkpoint = null;
        }
    }

    void AoCarregarCena(Scene cena, LoadSceneMode modo)
    {
        //um checkpoint de outro nível não se aplica a este
        if (cena.name != cenaCheckpoint)
            checkpointAtivo = false;
    }

    //chamado pelo PlayerHealth no arranque: se morrer antes do 1.º checkpoint, volta ao início
    public void DefinirPontoInicial(Vector3 posInicial)
    {
        if (checkpointAtivo) 
            return;

        ultimaPos = posInicial;
        cenaCheckpoint = SceneManager.GetActiveScene().name;
    }

    public void AtualizarCheckpoint(Vector3 novaPosicao)
    {
        ultimaPos = novaPosicao;
        checkpointAtivo = true;
        cenaCheckpoint = SceneManager.GetActiveScene().name;
        
        //SAVE
        if (PlayerController.Instance != null && PlayerController.Instance.TryGetComponent(out PlayerHealth vida))
            vida.GuardarCheckpoint(novaPosicao);
    }

    //morreu um peluche: volta ao checkpoint SEM recarregar a cena e repõe os inimigos
    public void RespawnCheckpoint()
    {
        if (PlayerController.Instance != null)
            PlayerController.Instance.Teleportar(ultimaPos);

        RegistoResetaveis.ResetarTodos();
    }

    //morreram os 5 peluches: recarrega o nível e esquece o checkpoint
    public void ReiniciarNivel()
    {
        checkpointAtivo = false;
        EstadoJogo.Libertar();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
