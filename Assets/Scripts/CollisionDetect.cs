using System.Collections;
using UnityEngine;

public class CollisionDetect : MonoBehaviour
{
    [SerializeField] GameObject thePlayer;
    [SerializeField] GameObject playerAnim;
    [SerializeField] AudioSource collisionFX;
    [SerializeField] GameObject mainCam;

    public void TriggerHit()
    {
        if (collisionFX != null)
            collisionFX.Play();

        if (thePlayer.TryGetComponent(out PlayerMovement movement))
            movement.enabled = false;

        if (playerAnim.TryGetComponent(out Animator anim))
        {
            if (anim.HasState(0, Animator.StringToHash("Stumble Backwards")))
                anim.Play("Stumble Backwards");
            else
                Debug.LogError("State 'Stumble Backwards' tidak ditemukan di Animator!");
        }

        if (mainCam.TryGetComponent(out Animator camAnim))
            camAnim.Play("CollisionCam");

        StartCoroutine(HandleDamageAndRecover());
    }

    IEnumerator HandleDamageAndRecover()
    {
        yield return new WaitForSeconds(1.5f);

        GameManager gm = FindObjectOfType<GameManager>();
        if (gm != null)
            gm.TakeDamage();

        if (gm != null && gm.lives > 0)
        {
            if (thePlayer.TryGetComponent(out PlayerMovement movement))
                movement.enabled = true;

            if (playerAnim.TryGetComponent(out Animator anim))
                anim.Play("Running");
        }

        // Hanya RollingLog yang dihancurkan
        RollingLog log = FindObjectOfType<RollingLog>();
        if (log != null)
        {
            log.DestroyAfterStumble();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Kalau RollingLog ? hanya aktif jika pakai tag "RollingLog"
        if (other.CompareTag("RollingLog"))
        {
            TriggerHit();
        }
        else
        {
            // Kalau obstacle biasa (tanpa tag apapun), tetap trigger efek
            TriggerHit();
        }
    }
}
