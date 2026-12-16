using UnityEngine;

public class BoidSpawner : MonoBehaviour
{

    [SerializeField] private BoxCollider bounds;
    [SerializeField] private GameObject boidPrefab;
    [SerializeField] private int boidCount;
    [SerializeField] private LayerMask wallMask;
    [SerializeField] private float spawnRadius = 0.5f;


    void Start()
    {
        for (int i = 0; i < boidCount; i++)
        {
            Vector3 spawnPos = GetSafeSpawnPosition();
            Quaternion spawnRot = Random.rotation;
            Instantiate(boidPrefab, spawnPos, spawnRot);
        }
    }
    Vector3 GetRandomPosition()
    {
        Vector3 center = bounds.center + bounds.transform.position;
        Vector3 size = bounds.size;

        float x = Random.Range(center.x - size.x / 2f, center.x + size.x / 2f);
        float y = Random.Range(center.y - size.y / 2f, center.y + size.y / 2f);
        float z = Random.Range(center.z - size.z / 2f, center.z + size.z / 2f);

        return new Vector3(x, y, z);
    }

    Vector3 GetSafeSpawnPosition()
    {
        for (int i = 0; i < 20; i++) // retry limit
        {
            Vector3 pos = GetRandomPosition();

            // check if inside wall
            if (!Physics.CheckSphere(pos, spawnRadius, wallMask))
            {
                return pos;
            }
        }

        // fallback 
        return GetRandomPosition();
    }
}
