using UnityEngine;

public class RandomSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject objectToSpawn;
    public int objectCount = 1;

    [Header("Area Bounds")]
    [Tooltip("Center position of the plane")]
    public Vector3 center = new Vector3(-18f, -0.5f, -17f);
    [Tooltip("Width (X) and Depth (Z) of the spawning plane")]
    public Vector2 planeSize = new Vector2(-18f, -17f);
    
    [Tooltip("Y position where objects will spawn")]
    public float spawnYHeight = 2f;

    void Start()
    {
        SpawnObjects();
    }

    public void SpawnObjects()
    {
        for (int i = 0; i < objectCount; i++)
        {
            // Calculate random offset within the plane bounds
            float randomX = Random.Range(-planeSize.x / 2f, planeSize.x / 2f);
            float randomZ = Random.Range(-planeSize.y / 2f, planeSize.y / 2f);

            // Combine center position with random offsets
            Vector3 spawnPosition = new Vector3(
                center.x + randomX, 
                spawnYHeight, 
                center.z + randomZ
            );

          GameObject enemy = GameObject.FindWithTag("Enemy");
          Debug.Log(enemy);
            // Setup Singleton
        if (enemy != null && enemy != this)
        {
            Destroy(gameObject);
            return;
        }
            // Instantiate the prefab with default rotation
            Instantiate(objectToSpawn, spawnPosition, Quaternion.identity);
        }
    }

    // Visualize the bounds directly in the Unity Editor scene view
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 cubeSize = new Vector3(planeSize.x, 0.1f, planeSize.y);
        Vector3 gizmoCenter = new Vector3(center.x, spawnYHeight, center.z);
        Gizmos.DrawWireCube(gizmoCenter, cubeSize);
    }
}