using System.Collections;
using UnityEngine;

public class SpawnEnemy : MonoBehaviour
{
    public bool start;
    public Transform enemySpawnPoint;
    public GameObject enemy;
    public bool wait;
    public float enemySpawnRate;
    public int spawnCounter;
    public int spawnCap;
    public Transform player;

    public float detectionDistance;

    void Update()
    {
        if(Vector3.Distance(player.position, transform.position) < detectionDistance)
        {
            if (!wait && start && spawnCounter < spawnCap)
            {
                GameObject newEnemy = Instantiate(enemy, enemySpawnPoint);
                newEnemy.GetComponent<BasicEnemy>().target = player;
                spawnCounter++;
                //newEnemy.transform.parent = null;
                StartCoroutine(WaitToSpawn());
            }
        }
    }

    public IEnumerator WaitToSpawn()
    {
        wait = true;
        yield return new WaitForSeconds(enemySpawnRate);
        wait = false;
    }
}
