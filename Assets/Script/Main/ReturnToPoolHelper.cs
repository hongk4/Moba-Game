// Tên file: ReturnToPoolHelper.cs
using UnityEngine;
using System.Collections;

public class ReturnToPoolHelper : MonoBehaviour
{
    public float lifeTime = 2f; // Thời gian hiệu ứng tồn tại
    private string _poolTag;

    // Được ObjectPooler gọi
    public void Setup(string tag)
    {
        _poolTag = tag;
    }

    // Được gọi mỗi khi object được SetActive(true)
    void OnEnable()
    {
        // Chính cái gameObject này (VFX) tự bắt đầu đếm giờ cho bản thân nó
        StartCoroutine(ReturnAfterDelay());
    }

    private IEnumerator ReturnAfterDelay()
    {
        yield return new WaitForSeconds(lifeTime);

        // Gọi ObjectPooler và trả lại CHÍNH MÌNH (this.gameObject)
        ObjectPooler.Instance.ReturnToPool(_poolTag, this.gameObject);
    }
}