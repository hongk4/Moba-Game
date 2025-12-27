using UnityEngine;

public class InputManager : MonoBehaviour
{
    // Các controller này sẽ được HeroBrain gán vào khi khởi tạo
    private MovementController _movementController;
    private CombatController _combatController;

    private Camera _mainCamera;

    // Joystick (Nếu bạn dùng)
   public ManagerJoyStick managerJoyStick;

    void Awake()
    {
        _mainCamera = Camera.main;
    }
    void OnEnable()
    {
        EventManager.OnAttackButtonPressed += HandleAttackInput;
    }

    // Hủy đăng ký để tránh lỗi khi object bị phá hủy
    void OnDisable()
    {
        EventManager.OnAttackButtonPressed -= HandleAttackInput;
    }

    // Hàm được gọi khi sự kiện được phát sóng
    private void HandleAttackInput()
    {
        if (_combatController != null)
        {
            _combatController.RequestAttack();
        }
    }
    public void Setup(MovementController mc, CombatController cc)
    {
        _movementController = mc;
        _combatController = cc;
    }

    void Update()
    {
        if (_movementController == null || _combatController == null) return;

        // Xử lý di chuyển
        // Ví dụ cho bàn phím, có thể thay bằng joystick
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        horizontal = managerJoyStick.inputHorizontal();
        vertical = managerJoyStick.inputVertical();

        Vector3 camForward = _mainCamera.transform.forward;
        Vector3 camRight = _mainCamera.transform.right;
        camForward.y = 0;
        camRight.y = 0;

        Vector3 moveDirection = (camForward * vertical + camRight * horizontal).normalized;
        _movementController.SetMoveDirection(moveDirection);

        // Xử lý tấn công
       /* if (Input.GetButtonDown("Fire1"))
        {
            Debug.Log("attack");
            _combatController.RequestAttack();
        }*/
    }
    /*public void OnAttackButton()
    {
        _combatController.RequestAttack();
    }*/
}