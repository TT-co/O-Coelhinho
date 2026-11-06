using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(EnemyAttack))]
public abstract class EnemyBase : MonoBehaviour
{
    [Header("Configuração Base")]
    public float velocidade = 3f;
    protected Transform jogador;
    protected SpriteRenderer sr;
    protected EnemyAttack ataque;

    protected virtual void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        ataque = GetComponent<EnemyAttack>();

        //procura automaticamente pelo jogador na cena
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            jogador = playerObj.transform;
    }

    protected virtual void Update()
    {
        if (jogador == null) 
            return;
        
        ComportamentoEspecifico();
    }

    //cada classe filha vai implementar o seu próprio comportamento (Patrulha vs Perseguição)
    protected abstract void ComportamentoEspecifico();

    protected void VirarSpritePara(Vector2 alvo)
    {
        if (alvo.x > transform.position.x)
            sr.flipX = false;
        else if (alvo.x < transform.position.x)
            sr.flipX = true;
    }
}