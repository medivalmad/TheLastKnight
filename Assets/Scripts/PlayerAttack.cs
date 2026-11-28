using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    public float attackRange = 1.5f;

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.jKey.wasPressedThisFrame)
        {
            Attack();
        }
    }

    void Attack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position, attackRange
        );

        foreach (Collider2D hit in hits)
        {
            if (hit.GetComponent<EnemyDamage>() != null)
            {
                PlayerScore playerScore = GetComponent<PlayerScore>();

                if (playerScore != null)
                {
                    playerScore.AddEnemyScore(200);
                }

                Destroy(hit.gameObject);
                Debug.Log("Inimigo derrotado!");
            }
        }
    }
}