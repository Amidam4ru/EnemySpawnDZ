using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField] private MoveTargetPoint[] _moveTargets;
    [SerializeField] private float _contactRadius = 1.0f;
    [SerializeField] private float _speed = 5f;

    private MoveTargetPoint _activeTarget;
    private int _targetIndex;

    private void OnValidate()
    {
        if (_moveTargets.Length < 2)
        {
            _moveTargets = new MoveTargetPoint[2];
        }
    }

    private void Start()
    {
        if (_moveTargets != null)
        {
            _targetIndex = 0;
            _activeTarget = _moveTargets[_targetIndex];
        }
    }

    private void Update()
    {
        if (_activeTarget != null)
        {
            if (Vector3.Distance(transform.position, _activeTarget.transform.position) < _contactRadius)
            {
                if (_targetIndex == _moveTargets.Length - 1)
                {
                    _targetIndex = 0;
                }
                else
                {
                    _targetIndex++;
                }

                _activeTarget = _moveTargets[_targetIndex];
            }

            transform.position = Vector3.MoveTowards(transform.position, _activeTarget.transform.position, _speed * Time.deltaTime);
        }
    }
}
