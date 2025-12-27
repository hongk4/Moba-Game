using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

  
    [Tooltip("Prefab rỗng chứa tất cả các script controller")]
    public GameObject heroLogicPrefab;

    [Tooltip("Dữ liệu của tướng để test, sẽ được thay thế bằng hệ thống chọn tướng sau này")]
    public HeroData heroToSpawn;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        if (heroLogicPrefab != null && heroToSpawn != null)
        {
            SpawnHero();
        }
        else
        {
            Debug.LogError("Vui lòng gán HeroLogicPrefab và CharacterData vào GameManager!");
        }
    }

    void SpawnHero()
    {
        // 1. Tạo một instance của prefab logic
        GameObject heroInstance = Instantiate(heroLogicPrefab, Vector3.zero, Quaternion.identity);

        // 2. Lấy bộ não của nó ra
        HeroBrain heroBrain = heroInstance.GetComponent<HeroBrain>();

        // 3. Gọi hàm Initialize, truyền toàn bộ dữ liệu của tướng vào
        // Đây là khoảnh khắc cỗ máy trống rỗng trở thành một vị tướng hoàn chỉnh
        if (heroBrain != null)
        {
            heroBrain.Initialize(heroToSpawn);
        }
    }
}