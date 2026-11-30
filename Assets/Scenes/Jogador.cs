using UnityEngine;

///<remarks>
/// Author: Teresa Cruz M16331
/// </remarks>
/// 
/// DESCRIÇÃO DOS COMPONENTES
/// Sprite Renderer -> já vinha no objeto
/// Box Collider 2D e Rigidbody 2D -> para não cair do cenário
/// Jogador.cs -> para controlar o jogador
public class Jogador : MonoBehaviour
{
    private Vector3 destino;
    public int score = 10;

    void Start()
    {
        score = 10;
        destino = transform.position;

        Time.timeScale = 1f;
    }

    void Update()
    {
        //se o score atingir zero o jogo termina
        if(score <= 0)
            return;

        //click esquerdo do rato para mover o jogador
        Rato();

        if(score <= 0)
            Time.timeScale = 0f;
    }

    void Rato()
    {   
        if (Input.GetMouseButtonDown(0)) {
            destino = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            destino.z = 0;
        }

        transform.position = destino;
    }

    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 200, 30), "Score: " + score);
        
        if(score <= 0) 
            GUI.Label(new Rect(Screen.width/2-40, Screen.height/2, 200, 30), "GAME OVER");
    }

    public void DiminuirScore(int x)
    {
        score -= x;
    }

    public void AumentarScore(int x)
    {
        score += x;
    }
}
