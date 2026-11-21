using UnityEngine;

/// <summary>Só segue o jogador dentro dos limites do corredor. O vignette passou para EfeitoFalhaEnergia.</summary>
[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour, IResetavel
{
    public Transform alvo;
    public float suavizacao = 5f;

    [Header("Chão do Corredor")]
    public SpriteRenderer chaoSpriteRenderer;

    private float posYInicial;
    private float minPermitido = float.NegativeInfinity;
    private float maxPermitido = float.PositiveInfinity;

    void Awake()
    {
        RegistoResetaveis.Registar(this);
    }

    void OnDestroy()
    {
        RegistoResetaveis.Remover(this);
    }

    void Start()
    {
        Camera cam = GetComponent<Camera>();
        posYInicial = transform.position.y;

        float metadeLargura = cam.orthographicSize * cam.aspect;

        //calcula automaticamente os limites com base no tamanho e na posição do chão
        if (chaoSpriteRenderer != null)
        {
            Bounds limites = chaoSpriteRenderer.bounds;
            minPermitido = limites.min.x + metadeLargura;
            maxPermitido = limites.max.x - metadeLargura;
        }

        if (alvo == null && PlayerController.Instance != null)
            alvo = PlayerController.Instance.transform;
    }

    void LateUpdate()
    {
        if (alvo == null) 
            return;

        //suavização independente da taxa de frames
        float t = 1f - Mathf.Exp(-suavizacao * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, PosicaoDesejada(), t);
    }

    Vector3 PosicaoDesejada()
    {
        float x = Mathf.Clamp(alvo.position.x, minPermitido, maxPermitido);
        return new Vector3(x, posYInicial, -10f);
    }

    //ao regressar a um checkpoint a câmara salta logo para o jogador
    public void ResetarEstado()
    {
        if (alvo != null)
            transform.position = PosicaoDesejada();
    }
}
