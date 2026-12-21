using System.Collections.Generic;
using UnityEngine;

public class EnemiesSpawn : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform player;
    public float spawnInterval = 3f;
    public float spawnRadius = 12f;
    public int maxEnemies = 10;

    private float timer;
    private List<GameObject> spawned = new List<GameObject>();

    void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    void Update()
    {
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
        if (enemyPrefab == null || player == null) return;

        float angle = Random.Range(0f, Mathf.PI * 2f);
        Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * spawnRadius;
        Vector3 pos = player.position + offset;
        pos.y = 1f;

        GameObject enemy = Instantiate(enemyPrefab, pos, Quaternion.identity);
        spawned.Add(enemy);
    }
}