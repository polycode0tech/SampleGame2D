using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Obstacles")]
    public GameObject[] obstaclePrefabs;   // لائحة بالعوائق
    public Transform spawnPoint;           // مكان التوليد الأساسي

    [Header("Spawn Settings")]
    public float spawnInterval = 2f;       // الوقت بين كل عائق
    public float minY = -2f;               // أقل ارتفاع ممكن
    public float maxY = 2f;                // أعلى ارتفاع ممكن

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnObstacle();
            timer = 0f;
        }
    }

    private void SpawnObstacle()
    {
        if (obstaclePrefabs.Length == 0 || spawnPoint == null) return;

        // اختيار عشوائي من الـ Prefabs
        int randomIndex = Random.Range(0, obstaclePrefabs.Length);
        GameObject prefabToSpawn = obstaclePrefabs[randomIndex];

        // اختيار Y عشوائي بين minY و maxY
        Vector3 spawnPos = spawnPoint.position;
        spawnPos.y = Random.Range(minY, maxY);

        // إنشاء العائق
        Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
    }
}
