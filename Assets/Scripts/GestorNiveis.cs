using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/*
Mudança de nível com ecrã preto. Cria-se sozinho na primeira utilização (não precisa de estar na cena)
e sobrevive entre cenas, tal como o seu ecrã preto.
Sequência: bloqueia o input -> (opcional) o jogador anda até às escadas -> fade para preto
                            -> carrega a cena -> fade a partir do preto -> devolve o controlo.
*/
public class GestorNiveis : MonoBehaviour
{
    private static GestorNiveis instance;

    public static GestorNiveis Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject("GestorNiveis");
                go.AddComponent<GestorNiveis>();
            }

            return instance;
        }
    }

    private const float DuracaoFade = 0.8f;
    private const float DuracaoFadePassagem = 0.4f;

    private CanvasGroup ecraPreto;
    private bool aTransitar;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        CriarEcraPreto();
    }

    void CriarEcraPreto()
    {
        GameObject go = new GameObject("EcraPreto", typeof(Canvas), typeof(CanvasGroup), typeof(Image));
        go.transform.SetParent(transform, false);

        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000; //por cima de toda a UI

        go.GetComponent<Image>().color = Color.black;

        ecraPreto = go.GetComponent<CanvasGroup>();
        ecraPreto.alpha = 0f;
        ecraPreto.blocksRaycasts = false;
    }

    /// <param name="cena">Nome da cena. Vazio = a cena seguinte no Build Settings.</param>
    /// <param name="pontoEscadas">Opcional: o jogador anda sozinho até esta posição antes do fade.</param>
    public void IrPara(string cena = null, Transform pontoEscadas = null)
    {
        if (aTransitar) 
            return;

        bool cenaExiste = string.IsNullOrEmpty(cena)
            ? SceneManager.GetActiveScene().buildIndex + 1 < SceneManager.sceneCountInBuildSettings
            : Application.CanStreamedLevelBeLoaded(cena);

        if (!cenaExiste)
        {
            Debug.LogWarning("GestorNiveis: a cena de destino não está no Build Settings");
            return;
        }

        StartCoroutine(Transicao(cena, pontoEscadas));
    }

    IEnumerator Transicao(string cena, Transform pontoEscadas)
    {
        aTransitar = true;
        EstadoJogo.BloquearApenasInput();

        //guarda as vidas dos peluches: o próximo nível (e um eventual game over nele) começam daqui
        if (PlayerController.Instance != null && PlayerController.Instance.TryGetComponent(out PlayerHealth vida))
            vida.GuardarNaSessao();

        yield return AndarAte(pontoEscadas);
        yield return Fade(1f, DuracaoFade);

        AsyncOperation carregamento = string.IsNullOrEmpty(cena)
            ? SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1)
            : SceneManager.LoadSceneAsync(cena);

        while (!carregamento.isDone)
            yield return null;

        yield return null; //deixa a cena nova arrancar (Awake/Start)
        yield return Fade(0f, DuracaoFade);

        EstadoJogo.Libertar();
        aTransitar = false;
    }

    IEnumerator AndarAte(Transform destino)
    {
        PlayerController jogador = PlayerController.Instance;

        if (jogador == null || destino == null) 
            yield break;

        float limite = Time.time + 5f; //segurança: se ficar preso, segue em frente

        while (Time.time < limite)
        {
            float dx = destino.position.x - jogador.transform.position.x;
            if (Mathf.Abs(dx) <= 0.15f) break;

            jogador.IniciarMovimentoAutomatico(dx);
            yield return null;
        }

        jogador.PararMovimentoAutomatico();
    }

    //usa tempo real porque o jogo pode estar parado durante a transição
    IEnumerator Fade(float alvo, float duracao)
    {
        ecraPreto.blocksRaycasts = true;

        float inicio = ecraPreto.alpha;
        
        for (float t = 0f; t < duracao; t += Time.unscaledDeltaTime)
        {
            ecraPreto.alpha = Mathf.Lerp(inicio, alvo, t / DuracaoFade);
            yield return null;
        }

        ecraPreto.alpha = alvo;
        ecraPreto.blocksRaycasts = alvo > 0.5f;
    }

    // ---------- Passagem dentro da mesma cena ----------

    public void Passagem(Vector2 destino)
    {
        if (aTransitar) 
            return;

        StartCoroutine(PassagemRotina(destino));
    }

    IEnumerator PassagemRotina(Vector2 destino)
    {
        aTransitar = true;
        EstadoJogo.BloquearApenasInput();

        yield return Fade(1f, DuracaoFadePassagem);

        if (PlayerController.Instance != null)
            PlayerController.Instance.Teleportar(destino);

        if (CameraFollow.Instance != null)
            CameraFollow.Instance.SaltarParaAlvo();

        yield return new WaitForSecondsRealtime(0.25f); //um instante no escuro (bom para um som)
        yield return Fade(0f, DuracaoFadePassagem);

        EstadoJogo.Libertar();
        aTransitar = false;
    }
}
