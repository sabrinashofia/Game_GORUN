using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement Instance;

    [Header("Speed Settings")]
    public float playerSpeed = 6f;
    public float horizontalSpeed = 3f;
    public float rightLimit = 5.5f;
    public float leftLimit = -5.5f;

    [Header("Magnet & Score")]
    public bool magnetActive = false;
    public int score = 0;

    private float currentSpeed;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        currentSpeed = playerSpeed;
        Debug.Log("Game dimulai. Kecepatan awal: " + currentSpeed);
    }

    private void Update()
    {
        // Gerak maju
        transform.Translate(Vector3.forward * Time.deltaTime * currentSpeed, Space.World);

        // Debug kecepatan saat tekan Space (opsional)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Current speed (saat tekan Space): " + currentSpeed);
        }

        // Gerak kiri
        if (transform.position.x > leftLimit &&
            (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)))
        {
            transform.Translate(Vector3.left * Time.deltaTime * horizontalSpeed);
        }

        // Gerak kanan
        if (transform.position.x < rightLimit &&
            (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)))
        {
            transform.Translate(Vector3.right * Time.deltaTime * horizontalSpeed);
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        Debug.Log("Score: " + score);
    }

    public void ActivateMagnet()
    {
        if (!magnetActive)
        {
            magnetActive = true;
            Debug.Log("Magnet diaktifkan PERMANEN.");
        }
    }
}
