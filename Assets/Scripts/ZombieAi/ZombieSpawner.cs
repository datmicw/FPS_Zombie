using UnityEngine;
using UnityEngine.AI;

public class ZombieSpawner : MonoBehaviour
{
    [Header("Cấu hình Zombie")]
    public GameObject[] zombiePrefabs;
    public int zombieCount = 10;

    [Header("Khu vực Spawn")]
    public float spawnRadius = 20f;
    public float spawnHeight = 0f;

    [Header("Thời gian Spawn")]
    public bool spawnOverTime = false;
    public float spawnDelay = 2f;

    private int spawned = 0;

    void Start()
    {
        if (spawnOverTime)
            StartCoroutine(SpawnZombiesOverTime());
        else
            SpawnAllAtOnce();
    }

    void SpawnAllAtOnce()
    {
        for (int i = 0; i < zombieCount; i++)
        {
            SpawnOneZombie();
        }
    }

    System.Collections.IEnumerator SpawnZombiesOverTime()
    {
        while (spawned < zombieCount)
        {
            SpawnOneZombie();
            spawned++;
            yield return new WaitForSeconds(spawnDelay);
        }
    }

    void SpawnOneZombie()
    {
        if (zombiePrefabs.Length == 0) return;

        int index = Random.Range(0, zombiePrefabs.Length);

        Vector3 randomPos = transform.position + Random.insideUnitSphere * spawnRadius;
        randomPos.y = spawnHeight;

        // ✅ Bảo đảm spawn trên NavMesh
        if (NavMesh.SamplePosition(randomPos, out NavMeshHit hit, 10f, NavMesh.AllAreas))
        {
            Instantiate(zombiePrefabs[index], hit.position, Quaternion.identity);
        }
        else
        {
            Debug.LogWarning("⚠️ Không tìm thấy vị trí NavMesh hợp lệ để spawn zombie!");
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}
