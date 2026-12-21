using System.Collections.Generic;
using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform spawnCenter;
    public float spawnRadius = 10f;
    public float spawnInterval = 3f;
    public int maxEnemies = 10;
    public float minDistanceFromPlayer = 6f;

    private float timer;
    private List<GameObject> spawned = new List<GameObject>();
    private Transform player;
    private PlayerHealth playerHealth;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerHealth = p.GetComponent<PlayerHealth>();
        }

        if (spawnCenter == null)
            spawnCenter = transform;
    }

    void Update()
    {
        if (playerHealth != null && playerHealth.IsDead) return;

        spawned.RemoveAll(e => e == null);

        timer += Time.deltaTime;
        if (timer >= spawnInterval && spawned.Count < maxEnemies)
        {
            timer = 0f;
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        if (enemyPrefab == null || spawnCenter == null) return;

        for (int attempt = 0; attempt < 20; attempt++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float radius = Random.Range(2f, spawnRadius);
            Vector3 pos = spawnCenter.position + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
            pos.y = spawnCenter.position.y + 1f;

            if (player != null && Vector3.Distance(pos, player.position) < minDistanceFromPlayer)
                continue;

            GameObject enemy = Instantiate(enemyPrefab, pos, Quaternion.identity);
            spawned.Add(enemy);
            return;
        }
    }
}