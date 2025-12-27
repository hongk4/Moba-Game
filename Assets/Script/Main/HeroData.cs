using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;

// Dòng này cho phép bạn tạo file asset bằng cách Chuột phải -> Create -> MOBA -> Character Data
[CreateAssetMenu(fileName = "New_HeroData", menuName = "MOBA/Hero Data")]
public class HeroData : ScriptableObject
{
    [Header("Info & UI")]
    public string heroName;
    public string heroTitle;
    public Sprite heroIcon;
    public Texture2D splashArt;
    [TextArea(3, 5)]
    public string description;

    [Header("Assets (Addressable References)")]
    public AssetReferenceGameObject modelPrefab; // Tham chiếu tới prefab model
    public AssetReference animatorOverrideController; // Tham chiếu tới bộ animation

    [Header("Abilities")]
    public List<AbilityData> abilities; // Danh sách 4 chiêu thức + nội tại

    [Header("Base Stats")]
    public float baseHealth;
    public float baseMoveSpeed;
    public float baseRotationSpeed;
    public float baseAttackDamage;
    public float baseMagicDamage;
    public float baseMana;
    public float baseAttackSpeed;
    public float baseCriticalHitChance;
    public float baseCriticalDamage;
    public float baseArmor;
    public float baseMagicResist;
   

    [Header("Stat Growth Per Level")]
    public float healthPerLevel;
    public float attackDamagePerLevel;
    public float magicDamagePerLevel;
    public float armorPerLevel;
    public float magicResistPerLevel;
    public float manaPerLevel;

   
    private void healthGrowthPerLevel(int level)
    {
        baseHealth = baseHealth + (healthPerLevel * level);
    }

    private void attackDamageGrowthPerLevel(int level)
    {
        baseAttackDamage = baseAttackDamage + (attackDamagePerLevel * level);
    }

    private void magicDamageGrowthPerLevel(int level)
    {
        baseMagicDamage = baseMagicDamage + (magicDamagePerLevel * level);
    }

    private void armorGrowthPerLevel(int level)
    {
        baseArmor = baseArmor + (armorPerLevel * level);
    }

    private void magicResistGrowthPerLevel(int level)
    {
        baseMagicResist = baseMagicResist + (magicResistPerLevel * level);
    }

    private void manaGrowthPerLevel(int level)
    {
        baseMana = baseMana + (manaPerLevel * level);
    }

    // ... và các thông số khác
}