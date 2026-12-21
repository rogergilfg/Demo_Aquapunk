using System.Collections;
using Unity.Hierarchy;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyController : MonoBehaviour
{
    [Header("Enemy Stats")]
    [SerializeField]
    private float currentHealth;
    [SerializeField]
    private float maxHealth;
    public bool death;
    [SerializeField] private float damage;
    [SerializeField] private bool isRanged;

    [Header("Movement")]
    [SerializeField]
    private float runSpeed;
    [SerializeField]
    private float walkSpeed;
    private Vector2 playerPos;
    private Vector2 selfPos;
    [SerializeField]
    private float stopingDistance;
    [SerializeField]
    private float slowingDistance;
    [SerializeField]
    private float retreatingDistance;
    [SerializeField]
    private float updateInterval = 0.3f;
    [SerializeField] private float maxY;
    [SerializeField] private float minY;
    [SerializeField] private Collider2D detectionCollider;
    [SerializeField] private Collider2D attackCollider;
    private bool canMove;
    public float stunTime;
    [SerializeField] private float hitTime;

    [Header("Combat")]
    [SerializeField] private float attackTime; //Duración de la animación de ataque
    [SerializeField] private GameObject attackColliderObject;
    [SerializeField] private float waitAfterRetreat = 1f;
    [SerializeField] private float maxRetreatTime = 2f; // Por si choca con algo
    private bool repositioning;
    [SerializeField] private GameObject projectile;
    [SerializeField] private Transform projectileSpawn;
    [SerializeField] private GameObject swooshSprite;
    private int lastAttackAnimationIndex;

    [Header("Audio")]
    [SerializeField] private AudioClip attackParried;
    [SerializeField] private AudioClip attackSound;
    [SerializeField] private AudioClip meleeHit;
    [SerializeField] private AudioClip rangedHit;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip alertSound;

    [Header("Other")]
    public GameObject player;
    private Rigidbody2D rb;
    private bool playerDetected;
    private bool attacking;
    private Coroutine followCoroutine;
    private float distanceToPlayer;
    private LevelManager lM;
    private Animator animator;
    [SerializeField] private GameObject[] aquathystParticles;
    private int currentAqParticle;
    [SerializeField] private float timeParticles;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        lM = FindAnyObjectByType<LevelManager>();
        attackColliderObject.SetActive(false);
        canMove = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (death || !playerDetected)
        {
            return;
        }

        //Giro y límite de movimiento
        playerPos = new Vector2(player.transform.position.x, player.transform.position.y);
        selfPos = new Vector2(transform.position.x, transform.position.y);

        if (playerPos.x > transform.position.x)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (playerPos.x < transform.position.x)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        if (rb.position.y > maxY)
        {
            rb.position = new Vector2(rb.position.x, maxY);
            if (rb.linearVelocityY > 0) rb.linearVelocityY = 0;
        }
        else if (rb.position.y < minY)
        {
            rb.position = new Vector2(rb.position.x, minY);
            if (rb.linearVelocityY < 0) rb.linearVelocityY = 0;
        }

        distanceToPlayer = (selfPos - playerPos).magnitude;

        if (repositioning)
        {
            return;
        }

        //Ataque
        if (distanceToPlayer <= stopingDistance)
        {
            rb.linearVelocity = new Vector2(0, 0);
            if (followCoroutine != null)
            {
                StopCoroutine(followCoroutine);
                followCoroutine = null;
                animator.SetBool("isRunning", false);
                animator.SetBool("isWalking", false);
            }

            if (!isRanged)
            {
                if (lM.meleeEnemiesAttacking <  lM.maxMeleeEnemiesAttacking && attacking == false && canMove == true)
                {
                    StartCoroutine(AttackCoroutine());
                    //Debug.Log(lM.meleeEnemiesAttacking);

                }
            }
            else if (isRanged)
            {
                if(lM.rangedEnemiesAttacking < lM.maxRangedEnemiesAttacking && attacking == false && canMove == true)
                {
                    StartCoroutine(AttackCoroutine());
                }
            }

            return;
        }

        //Reactivación del movimiento tras atacar
        if (followCoroutine == null)
        {
            followCoroutine = StartCoroutine(FollowingPlayerCoroutine());
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (death)
        {
            return;
        }

        //Detección del collider de visión
        if (detectionCollider.IsTouching(other))
        {
            if (other.gameObject.tag == "Player" && playerDetected == false)
            {
                Debug.Log("Player detected");
                player = other.gameObject;
                DetectPlayer();
            }
        }

        //Detección del collider 
        if (attackCollider.IsTouching(other))
        {
            if(other.gameObject.tag == "Player")
            {
                Debug.Log("Ahí te di mamarracho");
                PlayerController playerController = other.gameObject.GetComponent<PlayerController>();
                if (playerController.isParrying)
                {
                    GetStunned(stunTime);
                    playerController.ParrySuccess();
                    AudioManager.instance.PlaySFX(attackParried, transform.position, 0.5f);
                }
                else
                {
                    playerController.TakeDamage(damage);
                }
            }
        }
    }

    public void DetectPlayer()
    {
        playerDetected = true;
        AudioManager.instance.PlaySFX(alertSound, transform.position, 0.2f);
        followCoroutine = StartCoroutine(FollowingPlayerCoroutine());
        StartCoroutine(AimToPlayerCoroutine());
    }

    /*private void FollowPlayer()
    {
        if (distanceToPlayer > stopingDistance)
        {
            Vector2 direction = (playerPos - selfPos).normalized;
            rb.linearVelocity = direction * speed;
        }
    }*/

    private IEnumerator FollowingPlayerCoroutine()
    {
        var wait = new WaitForSeconds(updateInterval);

        while (true)
        {
            //Si no está atacando, se mueve hacia el player
            if (!attacking && canMove)
            {
                Vector2 toPlayer = (Vector2)player.transform.position - rb.position;
                float distance = toPlayer.magnitude; 

                if (distance <= stopingDistance)
                {
                    rb.linearVelocity = Vector2.zero;
                }
                else
                {
                    if(distanceToPlayer <= slowingDistance)
                    {
                        rb.linearVelocity = toPlayer.normalized * walkSpeed;
                        animator.SetBool("isWalking", true);
                        animator.SetBool("isRunning", false);
                    }
                    else
                    {
                        rb.linearVelocity = toPlayer.normalized * runSpeed;
                        animator.SetBool("isRunning", true);
                        animator.SetBool("isWalking", false);
                    }
                }
            }

            yield return wait;
        }
    }

    private IEnumerator AimToPlayerCoroutine()
    {
        var wait = new WaitForSeconds(updateInterval);

        while (true)
        {
            //Los enemigos a distancia siempre apuntan al player
            if (projectileSpawn != null)
            {
                Vector2 direction = (Vector2)player.transform.position - (Vector2)projectileSpawn.position;
                projectileSpawn.right = direction;
            }

            yield return wait;
        }
    }

    private IEnumerator AttackCoroutine()
    {
        attacking = true;

        if (!isRanged)
        {
            lM.meleeEnemiesAttacking += 1;
        }
        else if (isRanged)
        {
            lM.rangedEnemiesAttacking += 1;
        }

        if (!isRanged)
        {
            int randomAttack = Random.Range(1, 4);
            animator.SetTrigger("Attack" + randomAttack);
            lastAttackAnimationIndex = randomAttack;
        }
        else if (isRanged)
        {
            animator.SetTrigger("Attack");
        }

        yield return new WaitForSeconds(attackTime);

        attacking = false;

        if (!isRanged)
        {
            lM.meleeEnemiesAttacking -= 1;
            StartCoroutine(RetreatCoroutine());
        }
        else if (isRanged)
        {
            lM.rangedEnemiesAttacking -= 1;
        }
    }
    public void AttackEvent() //Se llama por animation Event
    {
        if (!isRanged)
        {
            if(attackColliderObject.activeSelf == false)
            {
                attackColliderObject.SetActive(true);
                if(lastAttackAnimationIndex < 3)
                {
                    swooshSprite.SetActive(true);
                }
            }
            else
            {
                attackColliderObject.SetActive(false);
                swooshSprite.SetActive(false);
            }
        }
        else if (isRanged)
        {
            Instantiate(projectile, projectileSpawn.position, projectileSpawn.rotation);
        }

        AudioManager.instance.PlaySFX(attackSound, transform.position);
    }

    public void TakeDamage(float _damage)
    {
        if (death)
        {
            return;
        }

        currentHealth -= _damage;
        if (currentHealth <= 0)
        {
            Debug.Log("enemigo muelto");
            Die();
            animator.SetTrigger("Death");
        }
        else
        {
            animator.SetTrigger("Hit");
            GetStunned(hitTime);
            Debug.Log("enemigo golpeado");
        }

        if (!isRanged)
        {
            swooshSprite.SetActive(false);
        }

        AudioClip hitsound;
        float hitVolume;
        if (isRanged)
        {
            hitsound = rangedHit;
            hitVolume = 0.4f;
        }
        else
        {
            hitsound = meleeHit;
            hitVolume = 0.1f;
        }
        AudioManager.instance.PlaySFX(hitsound, transform.position, hitVolume);
    }

    private void Die()
    {
        death = true;
        canMove = false;
        CancelInvoke(nameof(StopStun));
        StopAllCoroutines();
        if (attacking)
        {
            if (!isRanged) lM.meleeEnemiesAttacking--;
            else if (isRanged) lM.rangedEnemiesAttacking--;
            attacking = false;
        }
        if (repositioning)
        {
            repositioning = false;
        }
        attackColliderObject.SetActive(false);
        rb.linearVelocity = Vector2.zero;
        animator.SetBool("isStunned", false);
        animator.SetBool("isWalking", false);
        animator.SetBool("isRunning", false);
        animator.ResetTrigger("Hit");
        if (!isRanged)
        {
            swooshSprite.SetActive(false);
        }

        AudioManager.instance.PlaySFX(deathSound, transform.position, 0.3f);
    }

    private IEnumerator RetreatCoroutine()
    {
        repositioning = true;
        animator.SetBool("isWalking", true);
        animator.SetBool("isRunning", false);

        float timer = 0;
        while(distanceToPlayer < retreatingDistance && timer < maxRetreatTime)
        {
            Vector2 direction = (selfPos - playerPos).normalized;
            rb.linearVelocity = direction * walkSpeed;
            timer += Time.deltaTime;
            yield return null;
        }

        rb.linearVelocity = Vector2.zero;
        animator.SetBool("isWalking", false);
        animator.SetBool("isRunning", false);
        yield return new WaitForSeconds(waitAfterRetreat);
        repositioning = false;
    }

    public void GetStunned(float _stunTime)
    {
        StopAllCoroutines();
        CancelInvoke(nameof(StopStun));

        followCoroutine = null;

        if (attacking)
        {
            if (!isRanged) lM.meleeEnemiesAttacking--;
            else lM.rangedEnemiesAttacking--;
        }

        canMove = false;
        attacking = false;
        repositioning = false;
        attackColliderObject.SetActive(false);
        rb.linearVelocity = Vector2.zero;
        animator.SetBool("isStunned", true);
        animator.SetBool("isWalking", false);
        animator.SetBool("isRunning", false);
        if (isRanged)
        {
            animator.ResetTrigger("Attack");
        }
        else
        {
            animator.ResetTrigger("Attack1");
            animator.ResetTrigger("Attack2");
            animator.ResetTrigger("Attack3");
            swooshSprite.SetActive(false);
        }
        Invoke("StopStun", _stunTime);
    }

    public void StopStun()
    {
        canMove = true;
        animator.SetBool("isStunned", false);
        if (followCoroutine == null)
        {
            followCoroutine = StartCoroutine(FollowingPlayerCoroutine());
        }
        if (isRanged)
        {
            StartCoroutine(AimToPlayerCoroutine());
        }
    }

    public void StartAquathystParticles()
    {
        aquathystParticles[currentAqParticle].SetActive(true);

        if(currentAqParticle < aquathystParticles.Length - 1)
        {
            currentAqParticle++;
            Invoke("StartAquathystParticles", timeParticles);
        }
    }

    //Visualizar collider de ataque
    private void OnDrawGizmos()
    {
        if (!attackColliderObject.activeSelf) return;

        Gizmos.color = Color.red;
        Transform t = attackColliderObject.transform;
        Gizmos.matrix = t.localToWorldMatrix;

        BoxCollider2D col = attackColliderObject.GetComponent<BoxCollider2D>();
        Gizmos.DrawWireCube(col.offset, col.size);
    }





    /* IEnumerator FollowingPlayerCoroutine()
     {
         while (true)
         {
             if (playerPos != null && attacking == false)
             {
                 selfPos = new Vector2(transform.position.x, transform.position.y);
                 playerPos = new Vector2(player.transform.position.x, player.transform.position.y);

                 FollowPlayer();
             }
             yield return new WaitForSeconds(0.3f);
         }
     }*/

}






























    //N <3