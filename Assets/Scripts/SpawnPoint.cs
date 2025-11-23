using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] private Quaternion _moveDirection;

    public Quaternion MoveDirection => _moveDirection;
}
