using UnityEngine;

public class HealthCollectible : MonoBehaviour
{
    [SerializeField] private int heartsValue = 1;
    [SerializeField] private AudioClip collectSound;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Tambah heart ke GameManager jika ada
            GameManager gm = FindObjectOfType<GameManager>();
            if (gm != null)
            {
                gm.AddHearts(heartsValue);
                Debug.Log("Nyawa ditambah: " + heartsValue);
            }
            else
            {
                Debug.LogWarning("GameManager tidak ditemukan!");
            }

            // Tambah ke MasterInfo jika dipakai
            MasterInfo.HeartsCount += heartsValue;

            // Putar suara
            if (collectSound != null)
            {
                AudioSource.PlayClipAtPoint(collectSound, transform.position);
            }

            // Hancurkan collectible
            Destroy(gameObject);
        }
    }
}
