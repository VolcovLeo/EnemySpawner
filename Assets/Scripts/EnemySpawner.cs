using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Enemy _enemyPrefab;
    [SerializeField] private SpawnPoint[] _spawnPoints;
    [SerializeField] private float _spawnDelay = 2f;

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        WaitForSeconds delay = new WaitForSeconds(_spawnDelay);

        while (enabled)
        {
            Spawn();

            yield return delay;
        }
    }

    private void Spawn()
    {
        SpawnPoint spawnPoint = GetRandomSpawnPoint();
        Enemy enemy = Instantiate(_enemyPrefab, spawnPoint.transform.position, Quaternion.identity);
        enemy.Init(spawnPoint.Direction);
    }

    private SpawnPoint GetRandomSpawnPoint()
    {
        int randomIndex = UnityEngine.Random.Range(0, _spawnPoints.Length);

        return _spawnPoints[randomIndex];
    }
}
