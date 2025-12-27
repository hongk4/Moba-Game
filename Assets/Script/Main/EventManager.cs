// EventManager.cs
using System;
using UnityEngine;

public static class EventManager
{
    // Tạo một sự kiện. Khi sự kiện này được "phát sóng", 
    // tất cả các hàm đã "đăng ký" sẽ được gọi.
    public static event Action OnAttackButtonPressed;
    public static event Action<Vector3> OnDirectionalSkillCasted;

    // Hàm để UI gọi khi nút được nhấn
    public static void RaiseAttackButtonPressed()
    {
        OnAttackButtonPressed?.Invoke(); // Invoke chỉ được gọi nếu có người đăng ký
    }
    public static void RaiseDirectionalSkillCasted(Vector3 direction)
    {
        Debug.Log("p");
        OnDirectionalSkillCasted?.Invoke(direction);
    }
}