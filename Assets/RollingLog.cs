using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class RollingLog : MonoBehaviour
{
    [Header("Rolling Settings")]
    public float rollSpeed = 360f; // Kecepatan rotasi visual
    public float destroyDistance = 100f; // Hancur kalau terlalu jauh dari player

    [Header("Target")]
    public Transform player;

    [Header("Collision Effect")]
    public AudioSource hitSFX;

    private NavMeshAgent agent;
    private bool hasHitPlayer = false;
    private bool isRolling = true;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (player == null && GameObject.FindWithTag("Player") != null)
            player = GameObject.FindWithTag("Player").transform;

        if (player != null)
        {
            agent.SetDestination(player.position);
        }
    }

    void Update()
    {
        if (isRolling)
        {
            // Rolling visual (berputar hanya jika belum tabrakan)
            transform.Rotate(Vector3.right * rollSpeed * Time.deltaTime);
        }

        // Auto-destroy kalau terlalu jauh dan belum tabrakan
        if (!hasHitPlayer && player != null && Vector3.Distance(transform.position, player.position) > destroyDistance)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasHitPlayer) return;

        if (other.CompareTag("Player"))
        {
            hasHitPlayer = true;
            isRolling = false; // Stop putaran

            // Stop NavMeshAgent supaya log tidak bergerak
            if (agent != null && agent.enabled)
            {
                agent.isStopped = true;
                agent.enabled = false;
            }

            // Efek suara (jika disediakan)
            if (hitSFX != null)
                hitSFX.Play();

            // Panggil efek tabrakan dari CollisionDetect
            CollisionDetect cd = FindObjectOfType<CollisionDetect>();
            if (cd != null)
            {
                cd.TriggerHit();
            }

            // Jangan langsung Destroy di sini!
            // Tunggu perintah dari CollisionDetect -> DestroyAfterStumble()
        }
    }

    // Dipanggil dari CollisionDetect setelah player pulih
    public void DestroyAfterStumble()
    {
        Destroy(gameObject);
    }
}
