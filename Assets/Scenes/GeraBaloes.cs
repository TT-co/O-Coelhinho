using UnityEngine;

///<remarks>
/// Author: Teresa Cruz M16331
/// </remarks>
public class GeraBaloes : MonoBehaviour
{
    public Jogador jogador;
    public GameObject balaoPrefab;
    private Color[] cores = {Color.red, Color.green, Color.blue, Color.yellow};

    void Start()
    {
        //instanciar um balão a cada 3 segundos
        InvokeRepeating(nameof(Gerar), 0f, 3f);
    }

    void Gerar()
    {
        if(jogador.score <= 0)
            return;
        
        float altura = Camera.main.orthographicSize;
        float largura = altura * Camera.main.aspect;

        //posicao aleatória dentro dos limites do ecra em Y
        Vector3 pos = new Vector3(Random.Range(-largura, largura), -altura - 1f, 0f);

        GameObject balao = Instantiate(balaoPrefab, pos, Quaternion.identity);
        balao.GetComponent<SpriteRenderer>().color = cores[Random.Range(0, cores.Length)]; //gerar cor aleatoriamente
        balao.GetComponent<Balao>().velocidade = Random.Range(3f, 8f); //gerar velocidade aleatoriamente
        balao.GetComponent<Balao>().jogador = jogador; //colocar o objeto jogador no balão para aumentar o score e diminuir
    }
}