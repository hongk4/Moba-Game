using System;
using System.Collections;
using UnityEngine;
using UnityEngine.VFX;
using Cinemachine;
using UnityEngine.EventSystems;


[RequireComponent(typeof(Rigidbody), typeof(CinemachineImpulseSource))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("Tốc độ di chuyển của nhân vật trên mặt đất")]
    public float moveSpeed = 5f;

    [Tooltip("Tốc độ xoay của nhân vật. Giá trị càng lớn, xoay càng nhanh.")]
    public float rotationSpeed = 15f;

    [Tooltip("Lực nhảy của nhân vật")]
    public float jumpForce = 8f;

    [Header("Ground Check Settings")]
    [Tooltip("Vị trí của điểm kiểm tra đất (tạo một Empty Object con của nhân vật và đặt dưới chân)")]
    public Transform groundCheck;

    [Tooltip("Bán kính của vòng tròn kiểm tra đất")]
    public float groundDistance = 0.4f;

    [Tooltip("Layer Mask để xác định đâu là 'mặt đất'")]
    public LayerMask groundMask;

    // Biến riêng tư
    private Rigidbody rb;
    private Vector3 moveDirection;
    private bool isGrounded;
    private Animator animator;

    // Tham chiếu Camera
    private Camera mainCamera;

    public VisualEffect levelUp;
    [SerializeField] private bool isLevelUp;
    [SerializeField] private bool isMoving;

    // Biến đếm combo
    [SerializeField] private int comboCounter = 0; // Bắt đầu từ 0 để dễ dàng làm việc với mảng

    [Tooltip("Thời gian cho phép để thực hiện đòn tiếp theo trong combo")]
    [SerializeField]
    private float comboResetTime = 1.2f;

    // Biến lưu thời gian của đòn đánh cuối cùng
    private float lastAttackTime;

    // Cờ kiểm tra xem nhân vật có đang tấn công không
    [SerializeField] private bool isAttacking = false;

    // Cờ để đệm lệnh tấn công
    private bool bufferedAttack = false;

    [Tooltip("Danh sách các Prefab VFX cho mỗi đòn trong combo (Attack 1, 2, 3)")]
    public VisualEffect[] vf;

    [Tooltip("Vị trí để tạo ra VFX, thường là một Empty Object con của vũ khí hoặc tay")]
    public Transform vfxAnchor;
    private CinemachineImpulseSource impulseSource;

    public ManagerJoyStick managerJoyStick;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        impulseSource = GetComponent<CinemachineImpulseSource>();
        rb.freezeRotation = true;
        mainCamera = Camera.main;
        isLevelUp = false;
        isMoving = false;
    }

    void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (Input.GetButtonDown("Fire1") && !EventSystem.current.IsPointerOverGameObject())
        {
            Attack();
        }

        CheckComboReset();

        if (isLevelUp)
        {
            moveDirection = Vector3.zero;
            isMoving = false;
            animator.SetBool("isWalking", false);
        }
        else
        {
            HandleMovement();
            HandleJump();
            HandleLevelUp();
        }
    }

    void FixedUpdate()
    {
        
        if (!isLevelUp)
        {
            // Di chuyển Rigidbody chỉ khi không thăng cấp
            Vector3 newPosition = rb.position + moveDirection * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(newPosition);
        }
    }

    private void HandleMovement()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        horizontalInput = managerJoyStick.inputHorizontal();
        verticalInput = managerJoyStick.inputVertical();

        Vector3 camForward = mainCamera.transform.forward;
        Vector3 camRight = mainCamera.transform.right;

        camForward.y = 0;
        camRight.y = 0;
        camForward.Normalize();
        camRight.Normalize();

        moveDirection = (camForward * verticalInput + camRight * horizontalInput).normalized;

        animator.SetBool("isWalking", moveDirection != Vector3.zero);
        isMoving = (moveDirection != Vector3.zero);

        if (isMoving)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    private void HandleJump()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
    private void HandleLevelUp()
    {
        if (!isMoving && Input.GetKey(KeyCode.K))
        {
            animator.SetTrigger("LevelUp");
            levelUp.Play();
            isLevelUp = true;
            StartCoroutine(ResetLevelUp(3f));
        }
    }

    IEnumerator ResetLevelUp(float timeReset)
    {
        yield return new WaitForSeconds(timeReset);
        isLevelUp = false;
    }

    private void Attack()
    {
        if (isAttacking)
        {
            if (comboCounter < vf.Length) // Kiểm tra nếu combo chưa đạt tối đa
            {
                bufferedAttack = true;
            }
            return;
        }

        // Bắt đầu hoặc tiếp tục combo
        // comboCounter đã được tăng ngay trước khi gọi animation
        animator.SetTrigger("Attack" + (comboCounter + 1)); // Animation Trigger vẫn là "Attack1", "Attack2",...
        isAttacking = true;
        lastAttackTime = Time.time;
    }

    private void CheckComboReset()
    {
        if (!isAttacking && !bufferedAttack && Time.time - lastAttackTime > comboResetTime)
        {
            comboCounter = 0;
        }
    }

    // Hàm này được gọi bởi Animation Event
    public void AttackFinished()
    {
        isAttacking = false;

        // Sau khi đòn đánh kết thúc, tăng biến đếm để chuẩn bị cho đòn tiếp theo
        // và kiểm tra xem có cần reset không
        if (bufferedAttack)
        {
            // Nếu có lệnh đệm, tăng comboCounter để thực hiện đòn tiếp theo
            comboCounter++;
            if (comboCounter >= vf.Length)
            {
                comboCounter = 0; // Reset nếu đã hết combo
            }
            bufferedAttack = false;
            Attack();
        }
        else
        {
            // Nếu không có lệnh đệm, kiểm tra xem có nên reset combo không
            // Dựa vào thời gian. Nếu không đánh tiếp, CheckComboReset sẽ xử lý.
            // Tăng comboCounter sau khi một đòn đánh kết thúc và không có đệm
            comboCounter++;
            if (comboCounter >= vf.Length)
            {
                comboCounter = 0; // Reset nếu đã hết combo
            }
        }
    }

    // Hàm này được gọi bởi Animation Event tại frame mong muốn của animation tấn công
    public void SpawnAttackVFX()
    {
        // Đảm bảo comboCounter nằm trong giới hạn của mảng vf
        if (comboCounter < vf.Length && vf[comboCounter] != null)
        {
            // --- SỬA ĐỔI QUAN TRỌNG ---
            // 1. Lấy VFX tương ứng với đòn đánh hiện tại
            VisualEffect currentVFX = vf[comboCounter];

            // 2. Đặt vị trí của VFX tại điểm vfxAnchor
            currentVFX.transform.position = vfxAnchor.position;

            // 3. Đặt HƯỚNG XOAY của VFX theo hướng xoay của NHÂN VẬT
            currentVFX.transform.rotation = transform.rotation;

            // 4. Kích hoạt hiệu ứng
            currentVFX.Play();
            if (comboCounter == 2)
            {
                impulseSource.GenerateImpulse();
            }
        }
    }
    public void OnAttackButton()
    {
        Attack();
    }
}