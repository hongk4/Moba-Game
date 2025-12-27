using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowSkillType : MonoBehaviour
{
    public bool ArrowTelepot;
    public bool ArrowDirectionSkill;
    public Animator animation;
    public MovementController movementController;
    void OnEnable()
    {
        Debug.LogWarning("ArrowSkillType is trying to enable!");
        EventManager.OnDirectionalSkillCasted += HandleDirectionalSkill;
    }

    void OnDisable()
    {
        Debug.LogWarning("ArrowSkillType DISABLED. Unsubscribing from event.");
        EventManager.OnDirectionalSkillCasted -= HandleDirectionalSkill;
    }

    // Hàm này sẽ tự động được gọi khi SkillAimingButton phát sóng sự kiện
    private void HandleDirectionalSkill(Vector3 direction)
    {
        // Đây là nơi bạn thực thi logic bắn chiêu thức
        // Bạn có thể cần một biến để biết chiêu nào đang được nhắm
        Debug.Log("Received skill cast event! Direction: " + direction);
        if (ArrowTelepot)
        {
            Debug.Log("tele");
            movementController.MainTelepot(direction, 100f);
        }
        // Ví dụ: Tạo một viên đạn và cho nó bay theo hướng 'direction'
        // GameObject projectile = Instantiate(projectilePrefab, player.position, Quaternion.LookRotation(direction));
        // projectile.GetComponent<Rigidbody>().velocity = direction * projectileSpeed;
    }
}
