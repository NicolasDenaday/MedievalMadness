using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private List<GameObject> enemiesToSpawn = new();
    [SerializeField] private Player player;
    [SerializeField] private List<Transform> spawnPoints = new();
    [SerializeField] private float spawnInterval = 5.0f;

    private Transform selectedPoint;
    private float actualInterval = 0.0f;
    private bool hasSpedUp = false;

    private void Update()
    {
        AdjustSpawnSpeed();

        if (actualInterval >= spawnInterval)
        {
            actualInterval = 0.0f;

            selectedPoint = spawnPoints[Random.Range(0, spawnPoints.Count)];

            
            GameObject selectedEnemyPrefab = enemiesToSpawn[Random.Range(0, enemiesToSpawn.Count)];

            Enemy enemy = Instantiate(selectedEnemyPrefab, selectedPoint.position, selectedPoint.rotation).GetComponent<Enemy>();
            enemy.GetPlayerTransform(player.transform);
        }
        else
        {
            actualInterval += Time.deltaTime;
        }
    }

    private void AdjustSpawnSpeed()
    {
        if (!hasSpedUp && GameManager.Instance != null && GameManager.Instance.GetKills() >= 5)
        {
            spawnInterval = 2.5f;
            hasSpedUp = true;
            Debug.Log("Spawn acelerado a " + spawnInterval + " segundos.");
        }
    }
}
