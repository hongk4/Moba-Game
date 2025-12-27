
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ManagerJoyStick : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    private Image imageJoyStickBg;
    private Image imageJoyStick;
    private RectTransform rectTransformJoyStickBg;
    private RectTransform rectTransformJoyStick;
    private Vector2 posInput;
    private Vector2 joystickBgSizeDelta;

    void Start()
    {
        // Lấy các component và lưu trữ tham chiếu
        imageJoyStickBg = GetComponent<Image>();
        rectTransformJoyStickBg = GetComponent<RectTransform>();

        // Lấy component Image và RectTransform của đối tượng con đầu tiên
        Transform child = transform.GetChild(0);
        imageJoyStick = child.GetComponent<Image>();
        rectTransformJoyStick = child.GetComponent<RectTransform>();

        // Lưu trữ kích thước của joystick background để tránh tính toán lại
        joystickBgSizeDelta = rectTransformJoyStickBg.sizeDelta;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Chuyển đổi tọa độ màn hình sang tọa độ cục bộ của RectTransform
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rectTransformJoyStickBg,
                eventData.position,
                eventData.pressEventCamera,
                out posInput))
        {
            // Chuẩn hóa vị trí đầu vào dựa trên kích thước của background joystick
            posInput.x /= joystickBgSizeDelta.x;
            posInput.y /= joystickBgSizeDelta.y;

            // Giới hạn độ lớn của vector đầu vào để joystick không di chuyển ra ngoài viền
            if (posInput.magnitude > 1.0f)
            {
                posInput = posInput.normalized;
            }

            // Cập nhật vị trí của joystick handle
            rectTransformJoyStick.anchoredPosition = new Vector2(
                posInput.x * (joystickBgSizeDelta.x / 2),
                posInput.y * (joystickBgSizeDelta.y / 2)
            );
        }
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        posInput = Vector2.zero;
        imageJoyStick.rectTransform.anchoredPosition = Vector2.zero;
    }
    public float inputHorizontal()
    {
        if (posInput.x != 0)
        {
            return posInput.x;
        }
        else
            return Input.GetAxis("Horizontal");
    }
    public float inputVertical()
    {
        if (posInput.y != 0)
        {
            return posInput.y;
        }
        else
            return Input.GetAxis("Vertical");
    }
}
