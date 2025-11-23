using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private Enemy _enemyPrefab;
    [SerializeField] private float _delay;
    [SerializeField] private SpawnPoint[] _spawnPoints;

    private WaitForSeconds _delayTime;
    private Coroutine _spawnCoroutine;

    private void Start()
    {
        _delayTime = new WaitForSeconds(_delay);
        _spawnCoroutine = StartCoroutine(SpawnEnemy());
    }

    private IEnumerator SpawnEnemy()
    {
        bool isWork = true;

        while (isWork)
        {
            SpawnPoint spawnPoint = _spawnPoints[Random.Range(0, _spawnPoints.Length)];
            Enemy enemy = Instantiate(_enemyPrefab);
            enemy.transform.rotation = spawnPoint.MoveDirection;
            enemy.transform.position = spawnPoint.transform.position;

            yield return _delayTime;
        }
    }
}
