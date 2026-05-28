using System.Collections;
using UnityEngine;

public class CleanPathSpawner : MonoBehaviour
{
    public GameObject[] groundTilePrefab;
    public int numberToSpawn = 50;

    private Vector3 nextSpawnPos = new Vector3(0, -0.26f, 0); // Start point
    private Vector3 spawnDirection = new Vector3(-0.71f, 0f, 0.71f); // Diagonal

    void Start()
    {
        StartCoroutine(SpawnTiles());
    }

    IEnumerator SpawnTiles()
    {
        for (int i = 0; i < numberToSpawn; i++)
        {
            GameObject prefab = groundTilePrefab[Random.Range(0, groundTilePrefab.Length)];
            GameObject tile = Instantiate(prefab, nextSpawnPos, Quaternion.identity);

            // Wait for 1 frame so bounds can be calculated correctly
            yield return null;

            // Get the length of the prefab along the spawn direction
            Bounds bounds = tile.GetComponent<Renderer>().bounds;
            float tileLength = Vector3.Project(bounds.size, spawnDirection).magnitude;

            nextSpawnPos += spawnDirection.normalized * tileLength;

            yield return new WaitForSeconds(0.5f);
        }
    }
}
