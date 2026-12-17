using System.Collections;
using UnityEngine;

public class SpawnCondutaCoelhos : MonoBehaviour
{
    [SerializeField] private GameObject inimigoPrefab;
    [SerializeField] private Transform pontoConduta; 
    [SerializeField] private float intervaloSpawn = 10f;
    [SerializeField] private bool bloquearSeQualquerInimigoExistirNaCena = true;

    private float offsetY = 0f;
    private int quantidade = 1;
    private float espacamentoX = 0.5f;

    private Coroutine rotinaSpawn;
    private bool spawnAtivo = false;
    private GameObject inimigoAtual;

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
            if (PodeSpawnarInimigo())
                SpawnarAgora();

            yield return new WaitForSeconds(intervaloSpawn);
        }
    }

    private bool InimigoDerrotado()
    {
        if (inimigoAtual == null || !inimigoAtual.activeInHierarchy)
            return true;

        EnemyBase enemyBase = inimigoAtual.GetComponentInChildren<EnemyBase>() ?? inimigoAtual.GetComponentInParent<EnemyBase>();
        if (enemyBase != null && !enemyBase.enabled)
            return true;

        return false;
    }

    private bool ExisteOutroInimigoAtivoNaCena()
    {
        if (!bloquearSeQualquerInimigoExistirNaCena)
            return false;

        EnemyBase[] inimigos = FindObjectsByType<EnemyBase>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        for (int i = 0; i < inimigos.Length; i++)
        {
            EnemyBase eb = inimigos[i];
            if (eb != null && eb.enabled && eb.gameObject.activeInHierarchy)
                return true;
        }

        return false;
    }

    private bool PodeSpawnarInimigo()
    {
        if (!InimigoDerrotado())
            return false;

        if (ExisteOutroInimigoAtivoNaCena())
            return false;

        return true;
    }

    public void SpawnarAgora()
    {
        if (inimigoPrefab == null || !PodeSpawnarInimigo())
            return;

        Transform origem = pontoConduta != null ? pontoConduta : transform;
        float baseX = origem.position.x;

        float posY = origem.position.y;
        if (PlayerController.Instance != null)
            posY = PlayerController.Instance.transform.position.y;

        posY += offsetY;

        int totalASpawnar = Mathf.Max(1, quantidade);
        for (int i = 0; i < totalASpawnar; i++)
        {
            float spawnX = baseX + (i * espacamentoX);
            Vector3 posSpawn = new Vector3(spawnX, posY, 0f);
            GameObject criado = Instantiate(inimigoPrefab, posSpawn, Quaternion.identity);

            //se já existia um inimigo ativo na mesma volta, evita empilhar vários
            if (i == 0)
                inimigoAtual = criado;
            else
                Destroy(criado);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            IniciarSpawn();
    }
}