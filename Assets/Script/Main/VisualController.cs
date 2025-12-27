using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.VFX;

[RequireComponent(typeof(Animator))]
public class VisualController : MonoBehaviour
{
    [SerializeField] private Transform modelAnchor; // Object trống để làm cha của model
    private Animator _animator;
    private GameObject _currentModelInstance;

    void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void Setup(AssetReferenceGameObject modelRef, AssetReference animOverrideRef)
    {
        // Tải và gắn model
        modelRef.LoadAssetAsync<GameObject>().Completed += (handle) =>
        {
            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                _currentModelInstance = Instantiate(handle.Result, modelAnchor);
                Animator modelAnimator = _currentModelInstance.GetComponent<Animator>();
                if(modelAnimator == null) {
                    Debug.Log("modelAnimator");
                }
                if (modelAnimator.avatar == null)
                {
                    Debug.Log("modelAnimator avatar");
                }
                if (modelAnimator != null && modelAnimator.avatar != null)
                {
                    // Lấy Avatar từ model và gán nó cho Animator chính của chúng ta
                    _animator.avatar = modelAnimator.avatar;
                    // Tắt animator trên model để tránh xung đột
                    modelAnimator.enabled = false;
                    Debug.Log("Sussesful");
                }
            }
        };

        // Tải và áp dụng Animator Override
        animOverrideRef.LoadAssetAsync<RuntimeAnimatorController>().Completed += (handle) =>
        {
            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                _animator.runtimeAnimatorController = handle.Result;
            }
        };
    }

    // Được CombatController gọi
    public void SpawnVFX(AssetReferenceGameObject vfxRef, Transform spawnPoint)
    {
        // 1. Kiểm tra xem AssetReference có hợp lệ không (có được gán asset không)
        if (vfxRef.RuntimeKeyIsValid())
        {
            // 2. Lấy GUID của asset để làm 'tag' cho pool.
            //    Đây là chìa khóa để biết phải hỏi xin object từ "hồ" nào.
            string poolTag = vfxRef.AssetGUID;

            // 3. Gọi đến Singleton ObjectPooler để lấy một hiệu ứng đã có sẵn
            GameObject vfxInstance = ObjectPooler.Instance.SpawnFromPool(poolTag, spawnPoint.position, spawnPoint.rotation);

            // 4. (Tùy chọn nhưng nên có) Kích hoạt lại hiệu ứng VFX nếu cần
            if (vfxInstance != null)
            {
                // Tìm component VisualEffect trên object vừa lấy ra từ pool
                VisualEffect vfxComponent = vfxInstance.GetComponent<VisualEffect>();
                if (vfxComponent != null)
                {
                    // Gửi một sự kiện "Play" để đảm bảo hiệu ứng chạy lại từ đầu
                    vfxComponent.Play();
                    
                }
            }
        }
    }
}