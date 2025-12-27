using UnityEngine;
using Cinemachine;

[RequireComponent(typeof(Rigidbody), typeof(CinemachineImpulseSource))]
public class MovementController : MonoBehaviour
{
    private Rigidbody _rb;
    private Animator _animator;

    private Vector3 _currentMoveDirection;
    private float _moveSpeed;
    private float _rotationSpeed;

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _animator = GetComponent<Animator>();
        _rb.useGravity = false;
        _rb.freezeRotation = true;
    }

    // Nhận dữ liệu thiết lập từ HeroBrain
    public void Setup(float speed, float rotSpeed)
    {
        _moveSpeed = speed;
        _rotationSpeed = rotSpeed;
    }

    // Nhận lệnh từ InputManager
    public void SetMoveDirection(Vector3 direction)
    {
        _currentMoveDirection = direction;
        _animator.SetBool("isWalking", direction != Vector3.zero);
    }

    void FixedUpdate()
    {
        if (_currentMoveDirection != Vector3.zero)
        {

            Vector3 newPosition = _rb.position + _currentMoveDirection * _moveSpeed * Time.fixedDeltaTime;
            _rb.MovePosition(newPosition);

            Quaternion targetRotation = Quaternion.LookRotation(_currentMoveDirection, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
        }
    }
    public void MainTelepot(Vector3 Direction, float distance)
    {
        Vector3 newPosition = _rb.position + Direction * distance * Time.fixedDeltaTime;
        _rb.MovePosition(newPosition);
        Quaternion targetRotation = Quaternion.LookRotation(Direction, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);

    }
}