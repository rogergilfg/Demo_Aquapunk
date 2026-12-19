using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float damage;
    [SerializeField] private float timeToDespawn;
    private Rigidbody2D rb;
    private bool returnToEnemy;
    private SpriteRenderer sprite;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponentInChildren<SpriteRenderer>();
        rb.linearVelocity = transform.right * speed;
        Destroy(gameObject, timeToDespawn);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!returnToEnemy)
        {
            if (other.CompareTag("Player"))
            {
                PlayerController player = other.GetComponent<PlayerController>();

                if(player.isParrying)
                {
                    Vector2 oppositeVelocity = -rb.linearVelocity;
                    sprite.flipX = true;
                    rb.linearVelocity = oppositeVelocity;
                    returnToEnemy = true;
                }
                else
                {
                    player.TakeDamage(damage);
                    Destroy(gameObject);
                }
            }
        }
        else
        {
            if (other.CompareTag("Enemy"))
            {
                other.GetComponent<EnemyController>().TakeDamage(damage);
                Destroy(gameObject);
            }
        }
    }
}
