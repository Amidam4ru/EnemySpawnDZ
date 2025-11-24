using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _speed;

    private Vector3 _moveDirection;

    private void Awake()
    {
        _moveDirection = Vector3.zero;
    }

    private void Update()
    {
        Debug.Log(_moveDirection);
        transform.Translate(_moveDirection * _speed * Time.deltaTime);
    }

    public void Initialization(Vector3 moveDirection, Vector3 position)
    {
        _moveDirection = moveDirection;
        transform.position = position;
    }
}
