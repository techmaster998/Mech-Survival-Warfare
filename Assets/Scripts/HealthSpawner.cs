using System.Collections;
using UnityEngine;

public class HealthSpawner : MonoBehaviour
{
    public GameObject healthPickup;
    public bool start;
    public bool wait;
    public float healthSpawnRate;
    public GameObject spawnedPickup;

    void Start()
    {
        GameObject newPickup = Instantiate(healthPickup, transform);
        spawnedPickup = newPickup;
    }
    void Update()
    {
        if (!wait && start && spawnedPickup == null)
        {
            StartCoroutine(WaitToSpawn());
        }
    }

    public IEnumerator WaitToSpawn()
    {
        wait = true;
        yield return new WaitForSeconds(healthSpawnRate);
        GameObject newPickup = Instantiate(healthPickup, transform);
        spawnedPickup = newPickup;
        wait = false;
    }
}
