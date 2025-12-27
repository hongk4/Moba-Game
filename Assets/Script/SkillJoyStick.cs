using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SkillAimingButton : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("UI References")]
    [Tooltip("GameObject cha chứa toàn bộ UI của joystick nhắm.")]
    public GameObject joystickAimingUI;

    [Tooltip("RectTransform của hình nền joystick.")]
    public RectTransform joystickBgRect;

    [Tooltip("RectTransform của nút điều khiển joystick.")]
    public RectTransform joystickControllerRect;

    [Header("Cancel Logic")]
    [Tooltip("Kéo GameObject của nút Hủy chiêu vào đây.")]
    public GameObject cancelSkillButton;
    public Color highlightCancelColor = Color.red;
    private bool isAimingToCancel = false;
    private Image cancelSkillImage;
    private Color originalCancelColor;

    // --- Biến cho màu joystick ---
    private Image joystickBgImage;
    private Image joystickControllerImage;
    private Color originalJoystickBgColor;
    private Color originalJoystickControllerColor;

    [Header("Skill Indicator Logic")]
    [Tooltip("Indicator hiển thị trong thế giới game (vd: mũi tên, vòng tròn AoE).")]
    public GameObject SkillIndicator;
    public GameObject SkillCircle_BgIndicator;
    [Tooltip("Transform của nhân vật để làm tâm xoay/di chuyển indicator.")]
    public Transform playerTransform; // Rất quan trọng: Kéo Transform của Player vào đây

    [Tooltip("Bật nếu indicator chỉ cần xoay theo hướng.")]
    public bool skillDirection = false;

    [Tooltip("Bật nếu indicator cần di chuyển trong một phạm vi.")]
    public bool skillCircleRange = false;
    [Tooltip("Bán kính của phạm vi kỹ năng trong đơn vị của game (world units).")]
    public float skillRangeRadius = 10f; // Ví dụ: bán kính 10 mét

    public Vector2 Direction { get; private set; }

    void Start()
    {
        // --- Setup ban đầu ---
        if (joystickAimingUI != null) joystickAimingUI.SetActive(false);
        if (SkillIndicator != null) SkillIndicator.SetActive(false);

        // Lấy thông tin ban đầu và ẩn nút Hủy chiêu
        if (cancelSkillButton != null)
        {
            cancelSkillImage = cancelSkillButton.GetComponent<Image>();
            if (cancelSkillImage != null) originalCancelColor = cancelSkillImage.color;
            cancelSkillButton.SetActive(false);
        }

        // Lấy Image component và màu gốc của joystick
        if (joystickBgRect != null)
        {
            joystickBgImage = joystickBgRect.GetComponent<Image>();
            if (joystickBgImage != null) originalJoystickBgColor = joystickBgImage.color;
        }
        if (joystickControllerRect != null)
        {
            joystickControllerImage = joystickControllerRect.GetComponent<Image>();
            if (joystickControllerImage != null) originalJoystickControllerColor = joystickControllerImage.color;
        }

        Direction = Vector2.zero;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (joystickAimingUI != null) joystickAimingUI.SetActive(true);
        if (cancelSkillButton != null) cancelSkillButton.SetActive(true);
        if (SkillIndicator != null)
        {
            SkillIndicator.SetActive(true); 
        }
        if (SkillCircle_BgIndicator != null)
        {
            SkillCircle_BgIndicator.SetActive(true);
        }

        // Đảm bảo indicator ở đúng vị trí khi bắt đầu nhắm
        UpdateSkillIndicator(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        // ----- Phần logic joystick vẫn giữ nguyên -----
        Vector2 posInput;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            joystickBgRect,
            eventData.position,
            eventData.pressEventCamera,
            out posInput))
        {
            float joystickRadius = joystickBgRect.sizeDelta.x / 2;
            Direction = Vector2.zero; // Reset direction
            if (posInput.magnitude > joystickRadius)
            {
                posInput = posInput.normalized * joystickRadius;
            }
            joystickControllerRect.anchoredPosition = posInput;

            if (posInput.magnitude > joystickRadius * 0.1f) // Thêm ngưỡng để tránh hướng bị giật ở tâm
            {
                Direction = posInput.normalized;
            }

            // ----- MỚI: Cập nhật vị trí/hướng của Skill Indicator -----
            UpdateSkillIndicator(eventData, posInput);
        }

        // ----- Phần logic hủy chiêu -----
        HandleCancelLogic(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // Ẩn tất cả UI và indicator
        if (joystickAimingUI != null) joystickAimingUI.SetActive(false);
        if (SkillIndicator != null)
        {
            SkillIndicator.SetActive(false);
        }
        if (SkillCircle_BgIndicator != null)
        {
            SkillCircle_BgIndicator.SetActive(false);
        }

        // Reset màu và trạng thái nút hủy
        ResetCancelLogic();

        // Quyết định Kích hoạt hay Hủy chiêu
        if (isAimingToCancel)
        {
            Debug.Log("Kỹ năng đã bị HỦY!");
        }
        else
        {
            if (Direction != Vector2.zero)
            {
                Debug.Log("Kích hoạt kỹ năng theo hướng: " + Direction);
                // Ví dụ: PlayerController.Instance.CastSkill(Direction);
                Vector3 camForward = Camera.main.transform.forward;
                camForward.y = 0;
                Vector3 camRight = Camera.main.transform.right;
                camRight.y = 0;
                Vector3 worldDirection = (camForward * Direction.y + camRight * Direction.x).normalized;

                // 2. "Phát sóng" sự kiện và gửi kèm hướng trong thế giới game
                EventManager.RaiseDirectionalSkillCasted(worldDirection);
            }
        }

        // Reset lại các biến cho lần dùng sau
        joystickControllerRect.anchoredPosition = Vector2.zero;
        Direction = Vector2.zero;
        isAimingToCancel = false;
    }

    // --- CÁC HÀM HỖ TRỢ ĐỂ CODE GỌN GÀNG HƠN ---

    void UpdateSkillIndicator(PointerEventData eventData, Vector2 posInput = default)
    {
        if (SkillIndicator == null || playerTransform == null) return;

        // CHẾ ĐỘ 1: Kỹ năng định hướng (xoay tại chỗ)
        if (skillDirection)
        {
            SkillIndicator.transform.position = playerTransform.position;
            if (Direction != Vector2.zero)
            {
                // --- SỬA ĐỔI BẮT ĐẦU ---

                // 1. Lấy hướng của camera và làm phẳng nó trên mặt đất (bỏ qua trục Y)
                Vector3 camForward = Camera.main.transform.forward;
                camForward.y = 0;
                camForward.Normalize();

                Vector3 camRight = Camera.main.transform.right;
                camRight.y = 0;
                camRight.Normalize();

                // 2. Tính toán hướng cuối cùng bằng cách kết hợp hướng từ joystick với hướng của camera
                // Direction.y (lên/xuống trên joystick) điều khiển hướng tiến/lùi theo camera
                // Direction.x (trái/phải trên joystick) điều khiển hướng trái/phải theo camera
                Vector3 worldDirection = (camForward * Direction.y + camRight * Direction.x).normalized;

                // 3. Sử dụng hướng đã được điều chỉnh theo camera này để xoay indicator
                if (worldDirection != Vector3.zero)
                {
                    SkillIndicator.transform.rotation = Quaternion.LookRotation(worldDirection);
                }

                // --- SỬA ĐỔI KẾT THÚC ---
            }
        }
        // CHẾ ĐỘ 2: Kỹ năng định vị (di chuyển trong một vòng tròn)
        else if (skillCircleRange)
        {
            float joystickRadius = joystickBgRect.sizeDelta.x / 2;
            if (joystickRadius == 0) return;

            float joystickMagnitudeRatio = posInput.magnitude / joystickRadius;

            // Tương tự, tính toán hướng di chuyển dựa trên camera
            Vector3 camForward = Camera.main.transform.forward;
            camForward.y = 0;
            camForward.Normalize();

            Vector3 camRight = Camera.main.transform.right;
            camRight.y = 0;
            camRight.Normalize();

            // posInput.normalized là hướng của joystick, tương đương với Direction
            Vector3 worldOffset = (camForward * posInput.normalized.y + camRight * posInput.normalized.x);

            SkillIndicator.transform.position = playerTransform.position + worldOffset * joystickMagnitudeRatio * skillRangeRadius;
        }
    }

    void HandleCancelLogic(PointerEventData eventData)
    {
        if (cancelSkillButton != null)
        {
            GameObject objectUnderPointer = eventData.pointerCurrentRaycast.gameObject;
            isAimingToCancel = (objectUnderPointer == cancelSkillButton);

            // Cập nhật phản hồi hình ảnh (màu sắc)
            if (cancelSkillImage != null) cancelSkillImage.color = isAimingToCancel ? highlightCancelColor : originalCancelColor;
            if (joystickBgImage != null) joystickBgImage.color = isAimingToCancel ? highlightCancelColor : originalJoystickBgColor;
            if (joystickControllerImage != null) joystickControllerImage.color = isAimingToCancel ? highlightCancelColor : originalJoystickControllerColor;
        }
    }

    void ResetCancelLogic()
    {
        if (cancelSkillButton != null)
        {
            cancelSkillButton.SetActive(false);
            if (cancelSkillImage != null) cancelSkillImage.color = originalCancelColor;
        }
        if (joystickBgImage != null) joystickBgImage.color = originalJoystickBgColor;
        if (joystickControllerImage != null) joystickControllerImage.color = originalJoystickControllerColor;
    }
}