using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform alvo; //jogador
    public float velocidadeSuave = 0.125f;

    void LateUpdate()
    {
        if (alvo != null)
        {
            //copia a posição X e Y do jogador, mas força o Z para -10 para a câmara não entrar no plano 2D
            Vector3 posicaoDesejada = new Vector3(alvo.position.x, alvo.position.y, -5f);
            
            //move a câmara suavemente até à posição do jogador
            Vector3 posicaoSuavizada = Vector3.Lerp(transform.position, posicaoDesejada, velocidadeSuave);
            transform.position = posicaoSuavizada;
        }
    }
}