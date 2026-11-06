using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public GameObject prefabAgulha; 
    public Transform pontoAtaque;  
    public float tempoEntreDisparos = 2f; 
    private float contadorTempo;

    private Transform jogador;
    private Collider2D colisorProprio;

    void Start()
    {
        colisorProprio = GetComponent<Collider2D>();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            jogador = player.transform;
        
    }

    //chamado diretamente pelas classes filhas (EnemyChaser ou EnemyPatrol) quando estão a atacar
    public void TentarAtacar()
    {
        if (jogador == null) 
            return;

        contadorTempo += Time.deltaTime;

        if (contadorTempo >= tempoEntreDisparos)
        {
            Disparar();
            contadorTempo = 0f;
        }
    }

    //se o inimigo fugir ou parar de atacar limpar o temporizador
    public void ResetarContador()
    {
        contadorTempo = 0f;
    }

    void Disparar()
    {
        if (prefabAgulha != null && pontoAtaque != null && jogador != null)
        {
            Vector2 direcao = (jogador.position - pontoAtaque.position).normalized;

            float angulo = Mathf.Atan2(direcao.y, direcao.x) * Mathf.Rad2Deg;
            Quaternion rotacaoDisparo = Quaternion.Euler(0f, 0f, angulo);

            GameObject novaAgulha = Instantiate(prefabAgulha, pontoAtaque.position, rotacaoDisparo);

            Collider2D colisorAgulha = novaAgulha.GetComponent<Collider2D>();
            if (colisorAgulha != null && colisorProprio != null)
                Physics2D.IgnoreCollision(colisorAgulha, colisorProprio);
            

            Rigidbody2D rbAgulha = novaAgulha.GetComponent<Rigidbody2D>();
            if (rbAgulha != null)
                rbAgulha.linearVelocity = direcao * 10f; 
            
        }
    }
}