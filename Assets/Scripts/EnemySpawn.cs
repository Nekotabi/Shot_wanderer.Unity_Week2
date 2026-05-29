using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

public class EnemySpawn : MonoBehaviour
{
    private Player player;
    [SerializeField]
    private GameObject enemyPrefab;
    private GameObject spawnObj;
    private Transform enemyPool;
    private NavMeshHit hit;
    private Vector3 randomPos;
    

    private const float waitTime = 2f;
    private const float spawnRadius = 20f;

    void Start()
    {
        player = GameObject.Find("Player").GetComponent<Player>();
        enemyPool = GameObject.Find("EnemyPool").GetComponent<Transform>();
        StartCoroutine(Spawn());
    }

    private IEnumerator Spawn()
    {
        yield return new WaitForSeconds(waitTime);

        while(!player.isDead)//プレイヤーが死亡判定を下すまで、敵を生み続ける。
        {
            randomPos = Random.insideUnitSphere* spawnRadius;

            if(NavMesh.SamplePosition(randomPos, out hit, 2.0f, NavMesh.AllAreas))
            {
                if(enemyPool.childCount != 0)   //プール内にあったら
                {
                    spawnObj = enemyPool.GetChild(0).gameObject;
                    spawnObj.transform.parent = null;
                    spawnObj.transform.position = hit.position;
                    spawnObj.SetActive(true);
                }
                else
                {
                    spawnObj = Instantiate(enemyPrefab, hit.position, Quaternion.identity);
                }
            }

            yield return new WaitForSeconds(waitTime);
        }

        //リザルト前に、敵のプールを破棄する。
        int enemyNumber = enemyPool.childCount;
        for(int i = enemyNumber--; i >= 0; i--)
        {
            Destroy(enemyPool.GetChild(i).gameObject);
        }
    }
}
