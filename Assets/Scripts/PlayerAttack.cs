using UnityEngine;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    public Transform pontoAtaque; 
    public float raioAtaque = 0.5f;
    public LayerMask camadaInimigo; 

    [Header("Arma")]
    public GameObject arma; 
    public float tempoVisivelArma = 0.2f; 

    void Update()
    {
        //pressiona F ou o Botão Esquerdo do Rato para atacar
        if (Input.GetKeyDown(KeyCode.F) || Input.GetMouseButtonDown(0))
        {
            Atacar();
        }
    }

    void Atacar()
    {
        Debug.Log("Tesourada, PAH!");

        //ativar a arma
        if (arma != null)
        {
            StopAllCoroutines();
            StartCoroutine(MostrarArmaTemporalmente());
        }

        //detetar perigo na área
        Collider2D[] alvos = Physics2D.OverlapCircleAll(pontoAtaque.position, raioAtaque, camadaInimigo);

        foreach (Collider2D inimigo in alvos)
        {
            //se a tesoura acertar numa agulha do inimigo, destrói a agulha (defesa bem-sucedida!)
            EnemyProjectile agulha = inimigo.GetComponent<EnemyProjectile>();
            if (agulha != null)
            {
                Debug.Log("PAH na agulha!!!");
                Destroy(agulha.gameObject);
                continue;
            }

            //se for o inimigo em si
            Debug.Log("Acertaste no inimigo");
            Destroy(inimigo.gameObject);
        }
    }

    IEnumerator MostrarArmaTemporalmente()
    {
        arma.SetActive(true);
        yield return new WaitForSeconds(tempoVisivelArma);
        arma.SetActive(false);
    }


    void OnDrawGizmosSelected()
    {
        if (pontoAtaque == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(pontoAtaque.position, raioAtaque);
    }
}