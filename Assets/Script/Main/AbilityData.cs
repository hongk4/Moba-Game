using UnityEngine;
using UnityEngine.AddressableAssets;

[CreateAssetMenu(fileName = "New AbilityData", menuName = "MOBA/Ability Data")]
public class AbilityData : ScriptableObject
{
    [Header("Info")]
    public string abilityName = "New Ability";
    public string description = "Ability Description";

    [Header("Animation")]
    [Tooltip("Tên của Trigger trong Animator để kích hoạt chiêu này (ví dụ: 'Attack1', 'Skill2')")]
    public string animationTriggerName;

    [Header("Combat Details")]
    [Tooltip("Thời gian chờ để combo bị reset sau khi dùng chiêu này")]
    public float comboResetTime = 1.2f;
    // Thêm các dữ liệu khác như sát thương, tầm xa, hồi chiêu... ở đây

    [Header("Visuals & Audio")]
    [Tooltip("Hiệu ứng hình ảnh (VFX) của chiêu thức này")]
    public AssetReferenceGameObject vfxPrefab;

    [Tooltip("Âm thanh khi thi triển")]
    public AudioClip castSound;
}