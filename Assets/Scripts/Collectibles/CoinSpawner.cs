using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private int coinsPerBatch = 4;
    [SerializeField] private float spawnYHeight = 0.7f;

    [Header("Area Bounds")]
    [Tooltip("Optional: the ground collider. When assigned, spawn bounds are derived from it automatically.")]
    [SerializeField] private Collider groundCollider;
    [Tooltip("Center position of the ground plane (used only if no ground collider is assigned)")]
    [SerializeField] private Vector3 groundCenter = new Vector3(-18f, -0.5f, -17f);
    [Tooltip("Width (X) and Depth (Z) of the ground plane (used only if no ground collider is assigned). A default Unity plane is 10x10.")]
    [SerializeField] private Vector2 groundSize = new Vector2(10f, 10f);
    [Tooltip("Keeps spawned objects this far away from the edges")]
    [SerializeField] private float edgeMargin = 0.5f;

    private int activeCoins = 0;

    private void Start()
    {
        if (coinPrefab == null)
        {
            Debug.LogError($"{nameof(CoinSpawner)}: coinPrefab is not assigned.", this);
            return;
        }

        // Adopt any coins already in the scene so the initial batch is counted.
        Coin[] existingCoins = FindObjectsByType<Coin>(FindObjectsInactive.Exclude);
        for (int i = 0; i < existingCoins.Length; i++)
        {
            existingCoins[i].SetSpawner(this);
        }
        activeCoins = existingCoins.Length;

        // If no coins exist at start, spawn the first batch right away.
        if (activeCoins == 0)
        {
            SpawnBatch();
        }
    }

    public void NotifyCoinCollected()
    {
        activeCoins--;
        if (activeCoins <= 0)
        {
            activeCoins = 0;
            SpawnBatch();
        }
    }

    private void SpawnBatch()
    {
        for (int i = 0; i < coinsPerBatch; i++)
        {
            SpawnOne();
        }
        activeCoins = coinsPerBatch;
    }

    private void SpawnOne()
    {
        Vector3 spawnPosition = GetRandomSpawnPosition();
        GameObject coinInstance = Instantiate(coinPrefab, spawnPosition, Quaternion.identity);

        if (coinInstance.TryGetComponent(out Coin coin))
        {
            coin.SetSpawner(this);
        }
        else
        {
            Debug.LogWarning($"{nameof(CoinSpawner)}: spawned prefab has no Coin component.", coinInstance);
        }
    }

    private Vector3 GetRandomSpawnPosition()
    {
        GetSpawnArea(out Vector3 center, out Vector2 size);
        float halfX = Mathf.Max(0f, size.x / 2f - edgeMargin);
        float halfZ = Mathf.Max(0f, size.y / 2f - edgeMargin);
        float randomX = Random.Range(-halfX, halfX);
        float randomZ = Random.Range(-halfZ, halfZ);
        return new Vector3(center.x + randomX, spawnYHeight, center.z + randomZ);
    }

    private void GetSpawnArea(out Vector3 center, out Vector2 size)
    {
        if (groundCollider != null)
        {
            Bounds bounds = groundCollider.bounds;
            center = bounds.center;
            size = new Vector2(bounds.size.x, bounds.size.z);
        }
        else
        {
            center = groundCenter;
            size = groundSize;
        }
    }

    private void OnDrawGizmosSelected()
    {
        GetSpawnArea(out Vector3 center, out Vector2 size);
        Gizmos.color = Color.yellow;
        Vector3 cubeSize = new Vector3(size.x, 0.1f, size.y);
        Vector3 gizmoCenter = new Vector3(center.x, spawnYHeight, center.z);
        Gizmos.DrawWireCube(gizmoCenter, cubeSize);
    }
}
