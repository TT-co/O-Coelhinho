using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform alvo; // O Jogador
    public float velocidadeSuave = 0.125f;
    public Vector3 offset = new Vector3(0, 1, -10); // Mantém o Z em -10 para ver o 2D

    void LateUpdate()
    {
        if (alvo != null)
        {
            Vector3 posicaoDesejada = alvo.position + offset;
            Vector3 posicaoSuavizada = Vector3.Lerp(transform.position, posicaoDesejada, velocidadeSuave);
            transform.position = posicaoSuavizada;
        }
    }
}
