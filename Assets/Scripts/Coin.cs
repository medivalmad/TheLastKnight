
using UnityEngine;

public class Coin : MonoBehaviour
{
    public int points = 100;
    public AudioClip coinSound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerScore player = other.GetComponent<PlayerScore>();

        if (player != null)
        {
            player.AddScore(points);

            if (coinSound != null)
            {
                AudioSource.PlayClipAtPoint(
                    coinSound,
                    Camera.main != null
                        ? Camera.main.transform.position
                        : transform.position,
                    0.5f
                );
            }

            Destroy(gameObject);
        }
    }
}
