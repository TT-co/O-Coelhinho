using UnityEngine;

/*
Segue o jogador. Com ZonaCamara na cena, nunca mostra nada fora da zona onde o jogador está.
*/
[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour, IResetavel
{
    public static CameraFollow Instance { get; private set; }
    public Transform alvo;
    public float suavizacao = 5f;

    //salto vertical
    private float suavizacaoVertical = 4f;
    private float zonaMortaVertical = 0f; //zona que a camara fica igual, só sobe se passar desta zona
    private float recentrarVertical = 2f; //velocidade que a camara vai descer para a altura do jogador depois do salto
    private PlayerController controlador;
    private float yFoco;        //altura que a câmara está a seguir (suavizada em relação ao jogador)
    private float yReferencia;  //altura do foco quando a zona começou: aí a câmara fica no centro da zona

    //[SerializeField] private float desvioVertical = 1f;

    //avanco da camara em relação ao jogador (para se visualizar o cenário á frente)
    private float avanco = 0.33f;
    private float suavizacaoAvanco = 2.5f;

    //info camara
    private Camera cam;
    private ZonaCamara zonaAtual;
    private float posYInicial;
    private float minPermitido = float.NegativeInfinity;
    private float maxPermitido = float.PositiveInfinity;

    private float direcao = 1f; //(positivo -> direita; negativo -> esquerda)
    private float avancoAtual;
    private float ultimoXAlvo;


    void Awake()
    {
        Instance = this;
        cam = GetComponent<Camera>();
        RegistoResetaveis.Registar(this);
    }

    void OnDestroy()
    {
        if (Instance == this) 
            Instance = null;

        RegistoResetaveis.Remover(this);
    }

    void Start()
    {
        posYInicial = transform.position.y;

        if (alvo == null && PlayerController.Instance != null)
            alvo = PlayerController.Instance.transform;

        if (alvo != null)
            controlador = alvo.GetComponent<PlayerController>();

        SaltarParaAlvo();
    }

    void LateUpdate()
    {
        if (alvo == null) 
            return;
        
        AtualizarAvanco();
        AtualizarFocoVertical();

        //suavização independente da taxa de frames, mais lenta na vertical
        Vector3 desejada = PosicaoDesejada();
        Vector3 posicao = transform.position;

        posicao.x = Mathf.Lerp(posicao.x, desejada.x, 1f - Mathf.Exp(-suavizacao * Time.deltaTime));
        posicao.y = Mathf.Lerp(posicao.y, desejada.y, 1f - Mathf.Exp(-suavizacaoVertical * Time.deltaTime));
        posicao.z = desejada.z;

        transform.position = posicao;
    }

    void AtualizarAvanco()
    {
        float dx = alvo.position.x - ultimoXAlvo;
        ultimoXAlvo = alvo.position.x;

        if (Mathf.Abs(dx) > 0.001f)
            direcao = Mathf.Sign(dx);

        float t = 1f - Mathf.Exp(-suavizacaoAvanco * Time.deltaTime);
        avancoAtual = Mathf.Lerp(avancoAtual, AvancoDesejado(), t);
    }

    float AvancoDesejado()
    {
        float meiaLargura = cam.orthographicSize * cam.aspect;
        return direcao * avanco * meiaLargura;
    }

    //no chão, o foco volta com calma à altura do jogador -- no ar, só segue se ele sair da zona morta
    void AtualizarFocoVertical()
    {
        bool noChao = controlador == null || controlador.NoChao;

        if (noChao)
        {
            float t = 1f - Mathf.Exp(-recentrarVertical * Time.deltaTime);
            yFoco = Mathf.Lerp(yFoco, alvo.position.y, t);
            return;
        }

        float dy = alvo.position.y - yFoco;

        if (dy > zonaMortaVertical)
            yFoco = alvo.position.y - zonaMortaVertical;
        else if (dy < -zonaMortaVertical)
            yFoco = alvo.position.y + zonaMortaVertical;
    }

    public void DefinirZona(ZonaCamara zona)
    {
        if (zona == zonaAtual)
            return;
        
        zonaAtual = zona;
        yReferencia = yFoco;
    }

    Vector3 PosicaoDesejada()
    {
        if (zonaAtual != null)
        {
            float meiaAltura = cam.orthographicSize;
            float meiaLargura = meiaAltura * cam.aspect;
            Bounds b = zonaAtual.Limites;

            float x = ClampSeguro(alvo.position.x + avancoAtual, b.min.x + meiaLargura, b.max.x - meiaLargura, b.center.x);
            float y = zonaAtual.SeguirVertical
                ? ClampSeguro(b.center.y + (yFoco - yReferencia), b.min.y + meiaAltura, b.max.y - meiaAltura, b.center.y)
                : b.center.y;

            return new Vector3(x, y, -10f);
        }

        return new Vector3(Mathf.Clamp(alvo.position.x + avancoAtual, minPermitido, maxPermitido), posYInicial, -10f);
    }

    //se a zona for mais pequena que a vista da câmara, fica centrada em vez de dar erro
    static float ClampSeguro(float valor, float min, float max, float centro)
    {
        return min > max ? centro : Mathf.Clamp(valor, min, max);
    }

    //salta logo para o jogador, sem deslizar (checkpoint, passagens, arranque do nível)
    public void SaltarParaAlvo()
    {
        if (alvo == null) 
            return;

        ZonaCamara zona = ZonaCamara.ProcurarZona(alvo.position);
        if (zona != null) 
            zonaAtual = zona;

        ultimoXAlvo = alvo.position.x;
        avancoAtual = AvancoDesejado();
        yFoco = alvo.position.y;
        yReferencia = yFoco;

        transform.position = PosicaoDesejada();
    }

    //ao regressar a um checkpoint a câmara salta logo para o jogador
    public void ResetarEstado()
    {
        SaltarParaAlvo();
    }


    // ***************************************************
        private Transform focoTemporario;
    private Vector2 offsetFocoTemporario;
    private float tamanhoOriginal;
    private float tamanhoAlvo;
    private bool emZoomTemporario;
    private float velocidadeZoomTemporario = 6f;

    public void FocarTemporariamente(Transform novoAlvo, float novoOrthographicSize, Vector2 offset, float velocidadeZoom = 6f)
    {
        if (novoAlvo == null || cam == null || !cam.orthographic)
            return;

        if (!emZoomTemporario)
            tamanhoOriginal = cam.orthographicSize;

        focoTemporario = novoAlvo;
        offsetFocoTemporario = offset;
        tamanhoAlvo = novoOrthographicSize;
        velocidadeZoomTemporario = velocidadeZoom;
        emZoomTemporario = true;
    }

    public void LibertarFocoTemporario(float velocidadeZoom = 6f)
    {
        if (!emZoomTemporario)
            return;

        emZoomTemporario = false;
        focoTemporario = null;
        velocidadeZoomTemporario = velocidadeZoom;
    }
}
