using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using UnityEngine.EventSystems;
using System.Collections;

public class VideoController : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private string nomeProximaCena = "Nivel 1";
    [SerializeField] private bool permitirSaltar = true;

    //Carregamento
    [SerializeField] private GameObject painelCarregamento;
    [SerializeField] private RectTransform carregamento;
    private float velEngrenagem = 180f;
    private float tempoCarregamento = 0.35f;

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

        if (painelCarregamento == null)
        {
            SceneManager.LoadScene(nomeProximaCena);
            return;
        }

        painelCarregamento.SetActive(true);
        StartCoroutine(RotinaCarregarCena(nomeProximaCena));
    }

    IEnumerator RotinaCarregarCena(string nomeCena)
    {
        float tempoDecorrido = 0f;

        AsyncOperation operacao = SceneManager.LoadSceneAsync(nomeCena);
        operacao.allowSceneActivation = false;

        while (operacao.progress < 0.9f || tempoDecorrido < tempoCarregamento)
        {
            tempoDecorrido += Time.unscaledDeltaTime;

            carregamento?.Rotate(0f, 0f, -velEngrenagem * Time.unscaledDeltaTime);

            yield return null;
        }

        operacao.allowSceneActivation = true;
    }
}