using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float damage;
    [SerializeField] private float damageToEnemy;
    [SerializeField] private float timeToDespawn;
    private Rigidbody2D rb;
    private bool returnToEnemy;
    private SpriteRenderer sprite;

    [Header("Audio")]
    [SerializeField] private AudioClip attackParried;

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

                    player.ParrySuccess();
                    AudioManager.instance.PlaySFX(attackParried, transform.position, 0.5f);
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
                if (!other.GetComponent<EnemyController>().death)
                {
                    other.GetComponent<EnemyController>().TakeDamage(damageToEnemy);
                    Destroy(gameObject);
                }
            }
        }
    }
}
