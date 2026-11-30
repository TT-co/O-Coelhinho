using UnityEngine;

///<remarks>
/// Author: Teresa Cruz M16331
/// </remarks>
/// 
/// DESCRIÇÃO DOS COMPONENTES
/// Sprite Renderer -> já vinha no objeto -> cor é gerida aleatoriamente pelo GeraBaloes
/// Circle Collider 2D -> para detetar o click do rato (OnMouseDown)
/// Balao.cs -> para mover o balão para cima, tratar do click e da saída do ecrã
/// para virar prefab arrastou-se o objeto da cena para uma pasta prefabs e apagou se o objeto da cena
public class Balao : MonoBehaviour
{
    public Jogador jogador;
    public float velocidade = 3f; //gerida aleatoriamente pelo GeraBaloes

    void Update()
    {
        transform.Translate(Vector3.up * velocidade * Time.deltaTime);

        //se o balão sair por cima deve ser destruído e diminuir score do jogador em 1
        float limiteEcra = Camera.main.orthographicSize + 1f;

        if(transform.position.y > limiteEcra)
        {
            Debug.Log("Destruir Balão");
            jogador.DiminuirScore(1);
            Destroy(gameObject);
        }
    }

    void OnMouseDown()
    {
        Debug.Log("Aumentar Score");
        jogador.AumentarScore(2);
        Destroy(gameObject);
    }
}