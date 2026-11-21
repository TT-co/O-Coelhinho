using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

/*
Pool partilhado de projéteis. Cria-se sozinho na primeira utilização (não precisa de ser posto na cena)
e é destruído com a cena
*/
public class PoolProjeteis : MonoBehaviour
{
    private static PoolProjeteis instance;

    public static PoolProjeteis Instance
    {
        get
        {
            if (instance == null)
                instance = new GameObject("PoolProjeteis").AddComponent<PoolProjeteis>();

            return instance;
        }
    }

    private readonly Dictionary<GameObject, ObjectPool<EnemyProjectile>> pools =
        new Dictionary<GameObject, ObjectPool<EnemyProjectile>>();

    public EnemyProjectile Obter(GameObject prefab, Transform atirador, Vector2 posicao, Vector2 direcao, float velocidade)
    {
        EnemyProjectile projetil = ObterPool(prefab).Get();
        projetil.Lancar(atirador, posicao, direcao, velocidade);

        return projetil;
    }

    ObjectPool<EnemyProjectile> ObterPool(GameObject prefab)
    {
        if (pools.TryGetValue(prefab, out ObjectPool<EnemyProjectile> existente))
            return existente;

        ObjectPool<EnemyProjectile> pool = null;

        pool = new ObjectPool<EnemyProjectile>(
            createFunc: () =>
            {
                EnemyProjectile p = Instantiate(prefab, transform).GetComponent<EnemyProjectile>();
                p.DefinirPool(pool);
                return p;
            },
            actionOnGet: p => p.gameObject.SetActive(true),
            actionOnRelease: p => p.gameObject.SetActive(false),
            actionOnDestroy: p => { if (p != null) Destroy(p.gameObject); },
            collectionCheck: false,
            defaultCapacity: 8);

        pools[prefab] = pool;
        
        return pool;
    }
}
