using UnityEngine;

public class HeroBrain : MonoBehaviour
{
    [Header("Chuyên Gia (Gắn trên cùng Prefab)")]
    [SerializeField] private InputManager inputManager;
    [SerializeField] private MovementController movementController;
    [SerializeField] private CombatController combatController;
    [SerializeField] private VisualController visualController;
    
    // Thêm các hệ thống khác như Health, Mana... ở đây

    // Hàm này được GameManager gọi khi tạo nhân vật
    public void Initialize(HeroData heroData)
    {
        // 1. Phân phát dữ liệu cho các chuyên gia tự thiết lập
        movementController.Setup(heroData.baseMoveSpeed, heroData.baseRotationSpeed);
        combatController.Setup(heroData.abilities);
        visualController.Setup(heroData.modelPrefab, heroData.animatorOverrideController);

        // 2. Kết nối các chuyên gia với nhau (nếu cần)
        // Ví dụ, InputManager cần biết nó phải ra lệnh cho ai
        inputManager.Setup(movementController, combatController);

        // ... các thiết lập khác ...
        gameObject.name = "Hero - " + heroData.heroName;
    }
}