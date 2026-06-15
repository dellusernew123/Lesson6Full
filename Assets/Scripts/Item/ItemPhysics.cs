using UnityEngine;

public class ItemPhysics : MonoBehaviour, IDraggable, IExplodable
{
    private Rigidbody _rigidbody;
    private Vector3 _targetPosition;
    private bool _isDragging;
    private float _draggingSpeed = 10f;
    
    [SerializeField] private float _forceMultiplier = 1;

    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (_isDragging)
        {
            Vector3 direction = _targetPosition - transform.position;

            _rigidbody.linearVelocity = direction * _draggingSpeed;
        }
    }

    public void StartDragging()
    {
        _isDragging = true;
        _rigidbody.useGravity = false;
    }

    public void StopDragging()
    {
        _isDragging = false;
        _rigidbody.useGravity = true;
    }

    public void UpdateTargetPosition(Vector3 targetPos)
    {
        _targetPosition = targetPos;
    }

    public void MakeExplosionForce(Vector3 explosionCenter)
    {
        Vector3 direction = -(explosionCenter - transform.position);
        _rigidbody.AddForce(direction.normalized * _forceMultiplier, ForceMode.Impulse);
    }
}
