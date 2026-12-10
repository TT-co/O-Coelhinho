using System.Collections;
using UnityEngine;

public class SpawnCondutaCoelhos : MonoBehaviour
{
    [SerializeField] private GameObject inimigoPrefab;
    [SerializeField] private Transform pontoConduta; // se ficar vazio, usa este próprio Transform

    private float offsetY = 0f;
    private int quantidade = 1;
    private float espacamentoX = 0.5f;

    private Coroutine rotinaSpawn;
    private bool spawnAtivo = false;


    public void IniciarSpawn()
    {
        if (spawnAtivo)
            return;

        spawnAtivo = true;
        rotinaSpawn = StartCoroutine(LoopSpawn());
    }

    public void PararSpawn()
    {
        spawnAtivo = false;

        if (rotinaSpawn != null)
        {
            StopCoroutine(rotinaSpawn);
            rotinaSpawn = null;
        }
    }

    private IEnumerator LoopSpawn()
    {
        while (spawnAtivo)
        {
            SpawnarAgora();
            yield return new WaitForSeconds(Mathf.Max(0.1f, 10f));
        }
    }

    public void SpawnarAgora()
    {
        if (inimigoPrefab == null)
        {
            Debug.LogWarning("SpawnCondutaCoelhos: falta atribuir o inimigoPrefab.", this);
            return;
        }

        Transform origem = pontoConduta != null ? pontoConduta : transform;
        float baseX = origem.position.x;

        float posY = origem.position.y;
        if (PlayerController.Instance != null)
            posY = PlayerController.Instance.transform.position.y;

        posY += offsetY;

        for (int i = 0; i < Mathf.Max(1, quantidade); i++)
        {
            float spawnX = baseX + (i * espacamentoX);
            Vector3 posSpawn = new Vector3(spawnX, posY, 0f);
            Instantiate(inimigoPrefab, posSpawn, Quaternion.identity);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            IniciarSpawn();
    }
}