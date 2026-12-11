using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private GameObject prefabAgulha;
    [SerializeField] private Transform pontoAtaque;
    [SerializeField] private float tempoEntreDisparos = 2f;
    [SerializeField] private float velocidadeProjetil = 10f;

    private float proximoDisparo;
    private bool aAtacar;

    [SerializeField] private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    //chamado pelo inimigo enquanto está a atacar; o primeiro disparo só sai após um tempo de reação
    public void TentarAtacar(Transform alvo)
    {
        if (!aAtacar)
        {
            aAtacar = true;
            proximoDisparo = Time.time + tempoEntreDisparos;
        }

        if (Time.time < proximoDisparo) 
            return;

        //TocarSom(somAtaque);
        proximoDisparo = Time.time + tempoEntreDisparos;

        Disparar(alvo.position);
    }

    //se o inimigo fugir, parar de atacar ou for resetado
    public void PararAtaque()
    {
        animator.SetBool("isAttacking", false);
        aAtacar = false;
    }

    void OnDisable()
    {
        animator.SetBool("isAttacking", false);
        aAtacar = false;
    }

    void Disparar(Vector2 posicaoAlvo)
    {
        animator.SetBool("isAttacking", true);

        if (prefabAgulha == null || pontoAtaque == null) 
            return;

        Vector2 origem = pontoAtaque.position;
        Vector2 direcao = (posicaoAlvo - origem).normalized;

        PoolProjeteis.Instance.Obter(prefabAgulha, transform, origem, direcao, velocidadeProjetil);
    }
}
