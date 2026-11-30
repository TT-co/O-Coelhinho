using UnityEngine;

/*
Segue o jogador. Com ZonaCamara na cena, nunca mostra nada fora da zona onde o jogador está.
Sem zonas, funciona como antes: corredor horizontal limitado pelo sprite do chão, com o Y fixo.
*/
[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour, IResetavel
{
    public static CameraFollow Instance { get; private set; }
    public Transform alvo;
    public float suavizacao = 5f;
    [SerializeField] private float desvioVertical = 1f;

    [Header("Chão do Corredor")]
    public SpriteRenderer chaoSpriteRenderer;

    private Camera cam;
    private ZonaCamara zonaAtual;

    private float posYInicial;
    private float minPermitido = float.NegativeInfinity;
    private float maxPermitido = float.PositiveInfinity;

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

        if (chaoSpriteRenderer != null)
        {
            float meiaLargura = cam.orthographicSize * cam.aspect;
            Bounds limites = chaoSpriteRenderer.bounds;
            minPermitido = limites.min.x + meiaLargura;
            maxPermitido = limites.max.x - meiaLargura;
        }

        if (alvo == null && PlayerController.Instance != null)
            alvo = PlayerController.Instance.transform;

        SaltarParaAlvo();
    }

    void LateUpdate()
    {
        if (alvo == null) 
            return;

        //suavização independente da taxa de frames
        float t = 1f - Mathf.Exp(-suavizacao * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, PosicaoDesejada(), t);
    }

    public void DefinirZona(ZonaCamara zona)
    {
        zonaAtual = zona;
    }

    Vector3 PosicaoDesejada()
    {
        if (zonaAtual != null)
        {
            float meiaAltura = cam.orthographicSize;
            float meiaLargura = meiaAltura * cam.aspect;
            Bounds b = zonaAtual.Limites;

            float x = ClampSeguro(alvo.position.x, b.min.x + meiaLargura, b.max.x - meiaLargura, b.center.x);
            float y = zonaAtual.SeguirVertical
                ? ClampSeguro(alvo.position.y + desvioVertical, b.min.y + meiaAltura, b.max.y - meiaAltura, b.center.y)
                : b.center.y;

            return new Vector3(x, y, -10f);
        }

        return new Vector3(Mathf.Clamp(alvo.position.x, minPermitido, maxPermitido), posYInicial, -10f);
    }

    //se a zona for mais pequena que a vista da câmara, fica centrada em vez de dar erro
    static float ClampSeguro(float valor, float min, float max, float centro)
    {
        return min > max ? centro : Mathf.Clamp(valor, min, max);
    }

    //salta logo para o jogador, sem deslizar (checkpoint, passagens, arranque do nível)
    public void SaltarParaAlvo()
    {
        if (alvo == null) return;

        ZonaCamara zona = ZonaCamara.ProcurarZona(alvo.position);
        if (zona != null) zonaAtual = zona;

        transform.position = PosicaoDesejada();
    }

    //ao regressar a um checkpoint a câmara salta logo para o jogador
    public void ResetarEstado()
    {
        SaltarParaAlvo();
    }
}
