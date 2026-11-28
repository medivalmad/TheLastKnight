
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int maxLives = 3;
    public int currentLives;
    public float fallLimit = -10f;

    public TMP_Text livesText;
    public AudioClip damageSound;

    private Vector3 spawnPosition;
    private Rigidbody2D rb;

    void Start()
    {
        currentLives = maxLives;
        spawnPosition = transform.position;
        rb = GetComponent<Rigidbody2D>();

        UpdateHUD();
    }

    void Update()
    {
        if (transform.position.y < fallLimit)
        {
            TakeDamage();
        }
    }

    public void TakeDamage()
    {
        currentLives--;

        if (damageSound != null)
        {
            AudioSource.PlayClipAtPoint(
                damageSound,
                Camera.main != null
                    ? Camera.main.transform.position
                    : transform.position,
                0.5f
            );
        }

        Debug.Log("Vidas restantes: " + currentLives);

        UpdateHUD();

        if (currentLives <= 0)
        {
            SceneManager.LoadScene(
                SceneManager.GetActiveScene().name
            );
        }
        else
        {
            Respawn();
        }
    }

    void Respawn()
    {
        rb.linearVelocity = Vector2.zero;
        rb.position = spawnPosition;
        transform.position = spawnPosition;
    }

    void UpdateHUD()
    {
        if (livesText != null)
        {
            livesText.text = "Vidas: " + currentLives;
        }
    }
}
