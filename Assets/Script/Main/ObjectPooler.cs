// Tên file: ObjectPooler.cs
using UnityEngine;
using UnityEngine.AddressableAssets;
using System.Collections.Generic; // Cần dùng List và Queue
using System.Threading.Tasks;
using System.Collections; // Cần dùng Task cho async/await

public class ObjectPooler : MonoBehaviour // Script này được gắn vào một GameObject trong Scene
{
    // =============== VỊ TRÍ CỦA LỚP POOL NẰM Ở ĐÂY ===============
    // Dòng [System.Serializable] rất quan trọng, nó cho phép Unity
    // hiển thị lớp này trong cửa sổ Inspector.
    [System.Serializable]
    public class Pool
    {
        [Tooltip("Tag duy nhất để gọi pool, thường là Asset GUID của prefab.")]
        public string tag;

        [Tooltip("Tham chiếu Addressable đến prefab cần được pool.")]
        public AssetReferenceGameObject prefabRef;

        [Tooltip("Số lượng object được tạo sẵn trong pool khi bắt đầu game.")]
        public int size;
    }
    // =============================================================

    // Biến Singleton
    public static ObjectPooler Instance;

    [Header("Pools To Initialize")]
    [Tooltip("Danh sách các pool sẽ được khởi tạo khi game bắt đầu.")]
    public List<Pool> pools; // Unity sẽ sử dụng lớp Pool ở trên để vẽ danh sách này

    // Biển "nhà kho" chứa các object đã được tạo
    private Dictionary<string, Queue<GameObject>> poolDictionary;

    void Awake()
    {
        Instance = this;
    }

    async void Start() // Dùng async void để có thể sử dụng await
    {
        poolDictionary = new Dictionary<string, Queue<GameObject>>();

        foreach (Pool pool in pools)
        {
            Queue<GameObject> objectPool = new Queue<GameObject>();

            // Tải prefab từ Addressables một cách bất đồng bộ
            var loadHandle = pool.prefabRef.LoadAssetAsync<GameObject>();
            await loadHandle.Task; // Chờ cho đến khi asset được tải xong

            if (loadHandle.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded)
            {
                // Sau khi có prefab, tạo ra các instance và đưa vào kho
                for (int i = 0; i < pool.size; i++)
                {
                    GameObject obj = Instantiate(loadHandle.Result);
                    obj.SetActive(false); // Quan trọng: giấu nó đi khi chưa dùng
                    objectPool.Enqueue(obj);
                }
                poolDictionary.Add(pool.tag, objectPool);
            }
            else
            {
                Debug.LogError($"Failed to load asset for pool with tag: {pool.tag}");
            }
            // Giải phóng bộ nhớ của handle sau khi tải xong
            Addressables.Release(loadHandle);
        }
    }

    public GameObject SpawnFromPool(string tag, Vector3 position, Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(tag))
        {
            Debug.LogWarning("Pool with tag " + tag + " doesn't exist.");
            return null;
        }

        Queue<GameObject> poolQueue = poolDictionary[tag];

        if (poolQueue.Count == 0)
        {
            Debug.LogWarning("Pool with tag " + tag + " is empty. Consider increasing its size.");
            return null;
        }

        GameObject objectToSpawn = poolQueue.Dequeue(); // Lấy object ra khỏi hàng đợi

        objectToSpawn.SetActive(true);
        objectToSpawn.transform.position = position;
        objectToSpawn.transform.rotation = rotation;

        // "Ra lệnh" cho script helper trên object đó
        ReturnToPoolHelper helper = objectToSpawn.GetComponent<ReturnToPoolHelper>();
        if (helper != null)
        {
            helper.Setup(tag);
        }
        else
        {
            // Quan trọng: Báo lỗi nếu prefab của bạn thiếu script này
            Debug.LogError("Pooled object is missing a ReturnToPoolHelper script!", objectToSpawn);
        }

        return objectToSpawn;
    }

    // Một hàm để các object tự trả mình về pool
    public void ReturnToPool(string tag, GameObject objectToReturn)
    {
        if (!poolDictionary.ContainsKey(tag))
        {
            Debug.LogWarning("Pool with tag " + tag + " doesn't exist. Destroying object.");
            Destroy(objectToReturn);
            return;
        }

        objectToReturn.SetActive(false);
        poolDictionary[tag].Enqueue(objectToReturn);
    }
   
}