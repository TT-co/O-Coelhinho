using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform alvo; 
    public float suavizacao = 5f; 
    
    [Header("Chão do Corredor")]
    public SpriteRenderer chaoSpriteRenderer;

    private float posYInicial; 
    private Camera cam;
    private float metadeLarguraCamara;
    private float minXCorredor;
    private float maxXCorredor;

    void Start()
    {
        posYInicial = transform.position.y;
        cam = GetComponent<Camera>();

        float alturaCamara = cam.orthographicSize;
        metadeLarguraCamara = alturaCamara * cam.aspect;

        //calcula automaticamente os limites com base no tamanho do chão e na posição dele
        if (chaoSpriteRenderer != null)
        {
            Bounds limitesChao = chaoSpriteRenderer.bounds;
            minXCorredor = limitesChao.min.x;
            maxXCorredor = limitesChao.max.x;
        }
    }

    void LateUpdate()
    {
        if (alvo == null) return;

        Vector3 posicaoDesejada = new Vector3(alvo.position.x, posYInicial, -10f);

        //calcula os limites permitidos para a câmara não sair de cima do chão
        float minPermitido = minXCorredor + metadeLarguraCamara;
        float maxPermitido = maxXCorredor - metadeLarguraCamara;

        posicaoDesejada.x = Mathf.Clamp(posicaoDesejada.x, minPermitido, maxPermitido);

        Vector3 posicaoSuavizada = Vector3.Lerp(transform.position, posicaoDesejada, suavizacao * Time.deltaTime);
        transform.position = posicaoSuavizada;
    }
}