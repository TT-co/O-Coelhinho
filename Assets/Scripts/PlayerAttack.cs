using UnityEngine;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    [Header("Ataque")]
    public Transform pontoAtaque; 
    public float raioAtaque = 0.5f;
    public LayerMask camadaInimigo; 
    public float distanciaAtaqueHorizontal = 0.6f; //distância do centro do player até ao ponto de ataque

    [Header("Arma")]
    public GameObject arma; 
    public float tempoVisivelArma = 0.2f; 

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (arma != null) 
            arma.SetActive(false);
    }

    void Update()
    {
        //atualiza dinamicamente a posição do ponto de ataque consoante o player está virado
        AtualizarPosicaoPontoAtaque();

        //pressiona F ou o Botão Esquerdo do Rato para atacar
        if (Input.GetKeyDown(KeyCode.F) || Input.GetMouseButtonDown(0))
            Atacar();
    }

    void AtualizarPosicaoPontoAtaque()
    {
        if (pontoAtaque == null || spriteRenderer == null) 
            return;

        //se flipX for falso (virado para a direita), o ataque vai para a direita. Se for verdadeiro, vai para a esquerda.
        float direcaoX = spriteRenderer.flipX ? -distanciaAtaqueHorizontal : distanciaAtaqueHorizontal;
        pontoAtaque.localPosition = new Vector3(direcaoX, pontoAtaque.localPosition.y, 0f);
    }

    void Atacar()
    {
        Debug.Log("Ataque efetuado!");

        //TO DO: APAGAR ativar a arma visualmente -> já não precisamos
        /*if (arma != null)
        {
            StopAllCoroutines();
            StartCoroutine(MostrarArmaTemporalmente());
        }*/

        //detetar alvos na área do ponto de ataque
        Collider2D[] alvos = Physics2D.OverlapCircleAll(pontoAtaque.position, raioAtaque, camadaInimigo);

        foreach (Collider2D alvo in alvos)
        {
            Debug.Log(alvo);
            //se acertar numa agulha disparada pelo inimigo
            if (alvo.CompareTag("Agulha"))
            {
                Debug.Log("Destruí a agulha do inimigo!");
                Destroy(alvo.gameObject);
                continue;
            }

            //se for o inimigo em si
            Debug.Log("Acertaste no inimigo!");
            Destroy(alvo.gameObject);
        }
    }

//TO DO: APAGAR ativar a arma visualmente -> já não precisamos
    IEnumerator MostrarArmaTemporalmente()
    {
        arma.SetActive(true);
        yield return new WaitForSeconds(tempoVisivelArma);
        arma.SetActive(false);
    }

    void OnDrawGizmosSelected()
    {
        if (pontoAtaque == null) 
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(pontoAtaque.position, raioAtaque);
    }
}