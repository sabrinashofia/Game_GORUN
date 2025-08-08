using UnityEngine;
using UnityEngine.AI;

public class LogSpawner : MonoBehaviour
{
    public GameObject logPrefab;
    public Transform target;
    public float spawnInterval = 4f;
    private float timer = 0f;

    void Update()
    {
        if (target == null) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnLog();
            timer = 0f;
        }
    }

    void SpawnLog()
    {
        Vector3 intendedPosition = transform.position;
        NavMeshHit hit;

        // Cari posisi terdekat ke NavMesh (maksimum 2 unit dari posisi sekarang)
        if (NavMesh.SamplePosition(intendedPosition, out hit, 1f, NavMesh.AllAreas))
        {
            GameObject log = Instantiate(logPrefab, hit.position, Quaternion.identity);

            // Set target jika agent valid
            NavMeshAgent agent = log.GetComponent<NavMeshAgent>();
            if (agent.isOnNavMesh)
            {
                agent.SetDestination(target.position);
            }

            RollingLog logScript = log.GetComponent<RollingLog>();
            if (logScript != null)
                logScript.player = target;
        }
        else
        {
            Debug.LogWarning("Gagal spawn log: Tidak menemukan NavMesh dekat posisi spawner.");
        }
    }
}
