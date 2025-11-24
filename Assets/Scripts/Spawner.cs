using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Spawner : MonoBehaviour
{
    [SerializeField] private Enemy _enemyPrefab;
    [SerializeField] private int _maxPoolCapasity = 10;
    [SerializeField] private float _delay;
    [SerializeField] private SpawnPoint[] _spawnPoints;

    private WaitForSeconds _delayTime;
    private Coroutine _spawnCoroutine;
    private ObjectPool<Enemy> _enemyPool;

    private void Awake()
    {
        _enemyPool = new ObjectPool<Enemy>(
            createFunc: () => InstantiateEnemy(),
            actionOnGet: (enemy) => ActionOnGet(enemy),
            actionOnRelease: (enemy) => enemy.gameObject.SetActive(false),
            actionOnDestroy: (enemy) => ActionOnDestroy(enemy),
            collectionCheck: true,
            defaultCapacity: 0,
            maxSize: _maxPoolCapasity);
    }

    private void Start()
    {
        _delayTime = new WaitForSeconds(_delay);
        _spawnCoroutine = StartCoroutine(SpawnEnemy());
    }

    private Enemy InstantiateEnemy()
    {
        Enemy enemy = Instantiate(_enemyPrefab);
        enemy.Dead += Release;

        return enemy;
    }

    private void ActionOnGet(Enemy enemy)
    {
        SpawnPoint spawnPoint = _spawnPoints[Random.Range(0, _spawnPoints.Length)];
        enemy.Initialization(spawnPoint.Target, spawnPoint.transform.position);
        enemy.gameObject.SetActive(true);
    }

    private void Release(Enemy enemy)
    {
        _enemyPool.Release(enemy);
    }

    private void ActionOnDestroy(Enemy enemy)
    {
        enemy.Dead -= Release;

        Destroy(enemy.gameObject);
    }

    private IEnumerator SpawnEnemy()
    {
        bool isWork = true;

        while (isWork)
        {
            _enemyPool.Get();

            yield return _delayTime;
        }
    }
}
