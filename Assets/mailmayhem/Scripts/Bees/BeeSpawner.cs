using System.Collections;
using UnityEngine;

public class BeeSpawner : MonoBehaviour
{
    public GameObject beePrefab; // Assign BeeSwarm prefab
    public Transform player; // Player reference
    public float spawnRate = 30f; // Spawn every 10 seconds
    public float spawnRadius = 10f; // Distance from player
    public int numberOfBees = 3;

    private void Start()
    {
        foreach (GameObject existingBee in GameObject.FindGameObjectsWithTag("BeeSpawn"))
        {
            Destroy(existingBee);
        }

        // Start the coroutine for spawning bees
        StartCoroutine(SpawnBeeSwarmWithDelay());
    }


    private IEnumerator SpawnBeeSwarmWithDelay()
    {
        Debug.Log("Waiting for 10 seconds before starting bee attacks...");
        yield return new WaitForSeconds(10); // Initial delay before first spawn
        StartCoroutine(SpawnBeeSwarmRepeatedly());
    }



    private IEnumerator SpawnBeeSwarmRepeatedly()
    {
        while (true)
        {
            SpawnBeeSwarm();
            yield return new WaitForSeconds(spawnRate);
        }
    }

    private void SpawnBeeSwarm()
    {
        Debug.Log("Spawning Bee Swarm!"); // Check if this prints in Console

        Vector3 spawnPosition = player.position + (Random.insideUnitSphere * spawnRadius);
        spawnPosition.y = player.position.y + 2;

        for (int i = 0; i < numberOfBees; i++)
        {
            Vector3 offset = new Vector3(Random.Range(-1f, 1f), Random.Range(0.5f, 2f), Random.Range(-1f, 1f));
            GameObject bees = Instantiate(beePrefab, spawnPosition + offset, Quaternion.identity);

            if (bees != null)
            {
                Debug.Log("Bee Spawned at: " + bees.transform.position);
                bees.GetComponent<BeeSwarmAI>().Initialize(player);
            }
            else
            {
                Debug.LogError("Failed to spawn bee! Check prefab assignment.");
            }
        }
    }
}
