using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class VideoController : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private string nomeProximaCena = "Nivel 1";
    [SerializeField] private bool permitirSaltar = true;

    private bool aCarregarCena;

    void Awake()
    {
        if (videoPlayer == null)
            videoPlayer = GetComponent<VideoPlayer>();

        if (videoPlayer != null)
            videoPlayer.loopPointReached += AoTerminarVideo;
    }

    void OnDestroy()
    {
        if (videoPlayer != null)
            videoPlayer.loopPointReached -= AoTerminarVideo;
    }

    void Update()
    {
        if (!permitirSaltar || aCarregarCena)
            return;

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0))
        {
            AvancarParaProximaCena();
        }
    }

    private void AoTerminarVideo(VideoPlayer vp)
    {
        AvancarParaProximaCena();
    }

    private void AvancarParaProximaCena()
    {
        if (aCarregarCena)
            return;

        aCarregarCena = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(nomeProximaCena);
    }
}