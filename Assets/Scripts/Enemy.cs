using UnityEngine;
using UnityEngine.Events;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _colisionRadius = 0.3f;

    private Target _target;

    public event UnityAction<Enemy> Dead;

    private void Update()
    {
        if (_target != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, _target.transform.position, _speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, _target.transform.position) <= _colisionRadius)
            {
                Dead?.Invoke(this);
            }
        }
    }

    public void Initialization(Target target, Vector3 position)
    {
        _target = target;
        transform.position = position;
    }
}
