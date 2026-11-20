using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager checkpoint;

    private Vector3 ultimaPos;
    private bool checkpointAtivo = false;
    private string cenaCheckpoint;

    void Awake()
    {
        if (checkpoint == null)
        {
            checkpoint = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else 
            Destroy(gameObject);
    }

    void OnDestroy()
    {
        if (checkpoint == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void DefinirPontoInicial(Vector3 posInicial)
    {
        if (!checkpointAtivo) 
        {
            ultimaPos = posInicial;
            cenaCheckpoint = SceneManager.GetActiveScene().name;
        }
    }

    public void AtualizarCheckpoint(Vector3 novaPosicao)
    {
        ultimaPos = novaPosicao;
        checkpointAtivo = true;
        cenaCheckpoint = SceneManager.GetActiveScene().name;
        Debug.Log("Ponto batido! Progresso guardado em: " + novaPosicao);
    }

    public void RespawnJogador(GameObject jogador)
    {
        Time.timeScale = 1f; 
        string cenaAlvo = !string.IsNullOrEmpty(cenaCheckpoint) ? cenaCheckpoint : SceneManager.GetActiveScene().name;

        SceneManager.LoadScene(cenaAlvo);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!checkpointAtivo) 
            return;

        GameObject jogador = GameObject.FindGameObjectWithTag("Player");
        if (jogador != null)
        {
            jogador.transform.position = ultimaPos;

            Rigidbody2D rb = jogador.GetComponent<Rigidbody2D>();
            if (rb != null)
                rb.linearVelocity = Vector2.zero;
        }
    }
}
