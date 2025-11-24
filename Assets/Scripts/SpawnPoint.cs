using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] private Vector3 _moveDirection;

    public Vector3 MoveDirection => _moveDirection;
}
