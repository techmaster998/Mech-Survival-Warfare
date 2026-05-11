using System.Collections;
using UnityEngine;

public class AmmoSpawner : MonoBehaviour
{
    public GameObject ammoPickup;
    public bool start;
    public bool wait;
    public float ammoSpawnRate;
    public GameObject spawnedPickup;
    void Start()
    {
        GameObject newPickup = Instantiate(ammoPickup, transform);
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
        yield return new WaitForSeconds(ammoSpawnRate);
        GameObject newPickup = Instantiate(ammoPickup, transform);
        spawnedPickup = newPickup;
        wait = false;
    }
}

