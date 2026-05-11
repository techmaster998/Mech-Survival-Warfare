using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemyChecker : MonoBehaviour
{
    public bool startCheck;
    public int enemyCount;
    public List<SpawnEnemy> enemySpawners = new List<SpawnEnemy>();
    public List<GameObject> enemies = new List<GameObject>();
    public ObjectSwitch switcher;

    // Update is called once per frame
    void Update()
    {
        if (startCheck)
        {
            var totalEnemyCount = 0;
            int counter = 0;
            for (int i = 0; i < enemySpawners.Count; i++)
            {
                if (enemySpawners[i].spawnCounter == enemySpawners[i].spawnCap && counter < enemySpawners.Count)
                {
                    totalEnemyCount += enemySpawners[i].spawnCap;
                    counter++;
                }
            }
            if(counter == 4)
            {
                enemies = GameObject.FindGameObjectsWithTag("Enemy").ToList();
                if (enemies.Count <= 0)
                {
                    switcher.DoThing();
                    startCheck = false;
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            startCheck = true;
        }
    }
}
