using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Animator))]
public class CombatController : MonoBehaviour
{
    private Animator _animator;
    private List<AbilityData> _abilities;

    // Tham chiếu đến VisualController để yêu cầu tạo VFX
    [SerializeField] private VisualController visualController;
    [SerializeField] private Transform vfxAnchor; // Điểm tạo VFX

    // Trạng thái combo
    private int _comboCounter = 0;
    private float _lastAttackTime;
    private bool _isAttacking = false;
    private bool _bufferedAttack = false;

    void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void Setup(List<AbilityData> abilities)
    {
        _abilities = abilities;
    }

    void Update()
    {
        // Kiểm tra reset combo
        if (!_isAttacking && !_bufferedAttack && Time.time - _lastAttackTime > CurrentAbilityResetTime())
        {
            _comboCounter = 0;
        }
    }

    public void RequestAttack()
    {
        if (_abilities == null || _abilities.Count == 0) return;

        if (_isAttacking)
        {
            // Đệm lệnh nếu combo chưa hết
            if (_comboCounter < _abilities.Count - 1)
            {
                _bufferedAttack = true;
            }
            return;
        }

        ExecuteAttack();
    }

    private void ExecuteAttack()
    {
        _isAttacking = true;
        _lastAttackTime = Time.time;
        AbilityData currentAbility = _abilities[_comboCounter];
        _animator.SetTrigger(currentAbility.animationTriggerName);
    }

    private float CurrentAbilityResetTime()
    {
        if (_abilities == null || _abilities.Count == 0) return 999f;
        // Trả về thời gian reset của đòn đánh cuối cùng trong combo
        int index = Mathf.Clamp(_comboCounter - 1, 0, _abilities.Count - 1);
        return _abilities[index].comboResetTime;
    }

    // --- CÁC HÀM GỌI BẰNG ANIMATION EVENT ---
    public void AE_AttackStarted()
    {
        _isAttacking = true; // Chắc chắn là đang tấn công
    }

    public void AE_SpawnVFX()
    {
        AbilityData currentAbility = _abilities[_comboCounter];
        visualController.SpawnVFX(currentAbility.vfxPrefab, vfxAnchor);
        // Có thể thêm âm thanh ở đây nữa
        // AudioSource.PlayOneShot(currentAbility.castSound);
    }

    public void AE_AttackFinished()
    {
        _isAttacking = false;

        if (_bufferedAttack)
        {
            _bufferedAttack = false;
            _comboCounter++;
            if (_comboCounter >= _abilities.Count) _comboCounter = 0;
            ExecuteAttack();
        }
        else
        {
            _comboCounter++;
            if (_comboCounter >= _abilities.Count) _comboCounter = 0;
        }
    }
}