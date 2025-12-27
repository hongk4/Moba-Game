using UnityEngine;

public class UIEventBridge : MonoBehaviour
{
    // Hàm này sẽ được gán cho sự kiện OnClick của nút
    public void HandleAttackButtonClick()
    {
        EventManager.RaiseAttackButtonPressed();
    }
}