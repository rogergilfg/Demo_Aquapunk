using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.InputSystem.Processors;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Player Stats")]
    [SerializeField]
    private float currentHealth;
    [SerializeField]
    private float maxHealth;
    [SerializeField]
    private float currentExtraHealth;
    [SerializeField]
    private float maxExtraHealth;
    [SerializeField]
    private float currentAq;    //Aq = mana, lo he puesto por aquatista
    [SerializeField]
    private float maxAq;
    public bool canMove;

    private bool isDead;

    private bool isDavid;
    [SerializeField] private GameObject davidAura;
      

    [Header("Movement")]    ////////////////////////////////////////////////////////////////
    [SerializeField]
    private float speed;

    [SerializeField]
    private float maxY;

    [SerializeField]
    private float minY;

    private float moveInputX;
    private float moveInputY;

    [Header("Attack")]  ////////////////////////////////////////////////////////////////
    [SerializeField]
    private GameObject attackCollider; //Provisional
    [SerializeField]
    private Collider2D attackTrigger;

    [SerializeField] 
    private float comboWindow = 0.35f;      //Tiempo en el que puedes encadenar el siguiente
    [SerializeField] 
    private float endCooldown = 0.35f;       //Pausa al terminar el combo antes de poder atacar de nuevo

    private int combo;
    private bool canAttack = true;
    [SerializeField]
    private float damage = 10f;
    [SerializeField]
    private float currentDamage;
    [SerializeField]
    private float attackTimer;
    [SerializeField]
    private float comboTimer;

    [SerializeField]
    private float timerAttack1;
    [SerializeField]
    private float timerAttack2;
    [SerializeField]
    private float timerAttack3;

    [Header("Bloqueo")] /////////////////////////////////////////////////
    [SerializeField]
    private bool isBlocking;
    [SerializeField]
    private float blockIndex;
    public bool isParrying;
    private Coroutine parryCoroutine;
    [SerializeField]
    private float parryWindow;
    [SerializeField] private float timeStopParry;

    [Header("Skills")]  /////////////////////////////////////////////////////////////////
    [SerializeField]
    private float costeSkill1;
    //
    private bool boost;
    [SerializeField]
    private float damageBoost;
    [SerializeField]
    private float durationSkill1;
    //
    private float durationTimerSkill1;
    [SerializeField]
    private float cooldownSkill1;
    //
    private float cooldownTimerSkill1;
    [SerializeField]
    private float extraAttackTime; //Tiempo que ralentiza los ataques
    [SerializeField] private GameObject auraSkill1;


    //Skill 2

    [SerializeField]
    private float costeSkill2;
    [SerializeField]
    private GameObject skill2Prefab;
    [SerializeField]
    private float damageSkill2;
    [SerializeField]
    private float cooldownSkill2;
    private float cooldownTimerSkill2;
    [SerializeField]
    private float durationSkill2;
    private float durationTimerSkill2;
    private bool skill2Active;
    [SerializeField]
    private Collider2D skill2Collider;
    [SerializeField]
    private List<Transform> enemiesSkill2;
    [SerializeField]
    private int maxEnemigosSkill2 = 1;

    [Header("Exhausted Mode")]
    [SerializeField] private float exhaustedDuration = 30f; // Segundos para recuperar toda la Aquatista
    private bool isExhausted;
    private Coroutine exhaustedCoroutine;
    [SerializeField] private GameObject exhausetedVignette;

    [Header("Audio")]
    [SerializeField] private AudioClip heartBeat;
    [SerializeField] private AudioClip shatterGlass;
    [SerializeField] private AudioClip powerUp;
    [SerializeField] private AudioClip errorSkill;
    [SerializeField] private AudioClip skill2Sound;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip getAq;
    [SerializeField] private AudioClip hitBlockedSound;

    [Header("Other")]       ///////////////////////////////////////////////////////////////////////////////
    private Rigidbody2D rb;
    [HideInInspector] public DialogueTrigger currentDialogue; //El NPC que tenemos al lado
    [HideInInspector] public bool inDialogue;
    private Animator animator;
    private PlayerInput playerInput;
    private LevelManager lM;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        lM = FindAnyObjectByType<LevelManager>();
        canMove = true;
    }

    // Update is called once per frame
    void Update()
    {
        if(isDead)
        {
            canMove = false;
        }


        if (combo == 0 && inDialogue == false)
        {
            //player mira a donde camina
            if (moveInputX > 0)
            {
                transform.localScale = new Vector3(1, 1, 1);
            }
            else if (moveInputX < 0)
            {
                transform.localScale = new Vector3(-1, 1, 1);
            }
        }


        // Pegando
        if (attackTimer > 0f)
        {
            attackTimer -= Time.deltaTime;

            if (attackTimer <= 0f)
            {
                //attackCollider.SetActive(false); //Cambiarlo por animation event

                if (combo >= 3)
                {
                    comboTimer = endCooldown;           // combo completo pequeño cooldown
                }
                else
                {
                    canAttack = true;                   // se puede encadenar el siguiente
                    comboTimer = comboWindow;
                }
            }
        }
        // Ventana de combo pa encadenar
        else if (comboTimer > 0f)
        {
            comboTimer -= Time.deltaTime;

            if (comboTimer <= 0f)
            {
                combo = 0;          // se acabó el tiempo: reinicia el combo
                canAttack = true;
                canMove = true;
                animator.SetInteger("Combo", 0);
            }
        }


        //cooldown de la skill 1
        if (boost == true)
        {
            durationTimerSkill1 -= Time.deltaTime;

            auraSkill1.SetActive(true);

            if (durationTimerSkill1 <= 0)
            { 
                boost = false;
                auraSkill1.SetActive(false);
            }

        }
        if (boost == false)
        { 
            cooldownTimerSkill1 -= Time.deltaTime;
        }

        //cooldown skill2
        if (cooldownTimerSkill2 > 0)
        {
            cooldownTimerSkill2 -= Time.deltaTime;
        }

        if (skill2Active == true)
        {
            durationTimerSkill2 -= Time.deltaTime;
            if (durationTimerSkill2 <= 0)
            {
                skill2Active = false;
            }
        }

    }

    private void FixedUpdate()
    {
        if (canMove == true && inDialogue == false)
        {
            Vector2 directionInput = playerInput.actions["Move"].ReadValue<Vector2>();
            moveInputX = directionInput.x;
            moveInputY = directionInput.y;

            if (transform.position.y > maxY)
            {
                transform.position = new Vector2(transform.position.x, maxY);
            }
            else if (transform.position.y < minY)
            {
                transform.position = new Vector2(transform.position.x, minY);
            }

            rb.linearVelocity = new Vector2(moveInputX * speed, moveInputY * speed);
            if(directionInput == Vector2.zero)
            {
                animator.SetBool("isWalking", false);
            }
            else
            {
                animator.SetBool("isWalking", true);
            }
        }
        else
        { 
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("isWalking", false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (skill2Collider.IsTouching(other))
        {
            if (!enemiesSkill2.Contains(other.transform) && other.tag == "Enemy")
            {
                enemiesSkill2.Add(other.transform);
            }
        }

        if (attackTrigger.IsTouching(other))
        {
            if (other.tag == "Enemy")
            {
                other.GetComponent<EnemyController>().TakeDamage(currentDamage);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (enemiesSkill2.Contains(other.transform) && other.tag == "Enemy")
        {
            enemiesSkill2.Remove(other.transform);
        }
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.started && currentDialogue != null)
        {
            currentDialogue.Interact();
        }
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.started && inDialogue == false)
        {
            //Tiempos Provisionales, se tendrá que ver con la animación
            if (canAttack == true)
            {  
                canAttack = false;
                canMove = false;
                combo++;

                switch (combo)
                {
                case 1:
                    currentDamage = damage + 3;
                        if (boost == false)
                        {
                            attackTimer = timerAttack1;
                            Debug.Log("Attack1");
                        }
                        else if (boost == true)
                        {
                            currentDamage += damageBoost;
                            attackTimer = timerAttack1 + extraAttackTime;
                            Debug.Log("Attack1Boosted");
                        }
                        break;

                case 2:
                    currentDamage = damage + 5;
                        if (boost == false)
                        {
                            attackTimer = timerAttack2;
                            Debug.Log("Attack2");

                        }
                        else if (boost == true)
                        {
                            currentDamage += damageBoost;
                            attackTimer = timerAttack2 + extraAttackTime;
                            Debug.Log("Attack2Boosted");
                        }
                        break;

                case 3:
                    currentDamage = damage + 10;
                        if (boost == false)
                        {
                            attackTimer = timerAttack3;
                            Debug.Log("Attack3");

                        }
                        else if (boost == true)
                        {
                            currentDamage += damageBoost;
                            attackTimer = timerAttack3 + extraAttackTime;
                            Debug.Log("Attack3Boosted");

                        }
                        break;
                }

                animator.SetInteger("Combo", combo);
                animator.SetTrigger("Attack");
                //attackCollider.SetActive(true); //Animation Event
            }
        }
    }

    public void StartAttackEvent()
    {
        attackCollider.SetActive(true);
    }

    public void EndAttackEvent()
    {
        attackCollider.SetActive(false);
    }

    public void OnSkill1(InputAction.CallbackContext context)
    {
        if (context.started && inDialogue == false && !isExhausted && !isDead)
        {
            if (cooldownTimerSkill1 > 0)
            {
                Debug.Log("Skill1 en cooldown");
                return;
            }
            else if (boost == true)
            {
                Debug.Log("Ya tienes el boost activo");
                return;
            }
            else if (currentAq < costeSkill1)
            {
                Debug.Log("No tienes suficiente Aq");
                AudioManager.instance.PlaySFX(errorSkill, transform.position, 0.7f);
                return;
            }
            else 
            {
                currentAq -= costeSkill1;
                durationTimerSkill1 = durationSkill1;
                cooldownTimerSkill1 = cooldownSkill1;
                boost = true;
                Debug.Log("Skill1");
                lM.UpdateAquathystBar(currentAq, maxAq);

                AudioManager.instance.PlaySFX(powerUp, transform.position, 0.7f);
            }
        }
    }

    public void OnSkill2(InputAction.CallbackContext context)
    {
        if (context.started && skill2Active == false && inDialogue == false && !isExhausted && !isDead)
        {
            if (cooldownTimerSkill2 > 0)
            {
                Debug.Log("Skill2 en cooldown");
                return;
            }
            if (currentAq < costeSkill2)
            {
                Debug.Log("No tienes suficiente Aq");
                AudioManager.instance.PlaySFX(errorSkill, transform.position, 0.7f);
                return;
            }

            Transform objetivo = GetEnemigoMasCercano();

            if (objetivo == null)
            {
                Debug.Log("No hay enemigos al alcance");
                return; 
            }

            currentAq -= costeSkill2;
            durationTimerSkill2 = durationSkill2;
            cooldownTimerSkill2 = cooldownSkill2;
            skill2Active = true;
            animator.SetTrigger("Distance");

            GameObject efecto = Instantiate(skill2Prefab, objetivo.position, Quaternion.identity, objetivo);

            objetivo.GetComponent<EnemyController>().TakeDamage(damageSkill2);

            lM.UpdateAquathystBar(currentAq, maxAq);

            AudioManager.instance.PlaySFX(skill2Sound, efecto.transform.position, 0.7f);

            Destroy(efecto, durationSkill2);
        }
    }

    public void OnBlock(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            parryCoroutine = StartCoroutine(ParryCoroutine());
            animator.SetBool("isBlocking", true);
            canMove = false;
        }
        else if (context.canceled)
        {
            if (parryCoroutine != null)
            { 
                StopCoroutine(parryCoroutine);
                parryCoroutine = null;
            }
            
            isParrying = false;
            isBlocking = false;
            canMove = true;

            animator.SetBool("isBlocking", false);
        }
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        lM.PauseGame();
    }

    private Transform GetEnemigoMasCercano()
    {
        Transform masCercano = null;
        float menorDistancia = Mathf.Infinity;

        for (int i = enemiesSkill2.Count - 1; i >= 0; i--)
        {
            Transform enemigo = enemiesSkill2[i];

            if (enemigo == null)
            {
                enemiesSkill2.RemoveAt(i);
                continue;
            }

            if (enemigo.GetComponent<EnemyController>().death)
            {
                continue;
            }

            float distancia = Vector2.Distance(transform.position, enemigo.position);

            if (distancia < menorDistancia)
            {
                menorDistancia = distancia;
                masCercano = enemigo;
            }
        }

        return masCercano;
    }

    public void ONDAVIDMODE(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            if (!isDavid)
            {
                isDavid = true;
                Debug.Log("David Mode ON");
                currentHealth = 6767;
                maxHealth = 6767;
                currentExtraHealth = 6969;
                maxExtraHealth = 6969;
                currentAq = 4020;
                maxAq = 4020;
                lM.UpdateLifeBar(currentHealth, maxHealth);
                lM.UpdateEmptyBar(currentExtraHealth, maxExtraHealth);
                lM.UpdateAquathystBar(currentAq, maxAq);
                davidAura.SetActive(true);
            }
            else
            {
                isDavid = false;
                Debug.Log("David Mode OFF");
                currentHealth = 12;
                maxHealth = 12;
                currentExtraHealth = 12;
                maxExtraHealth = 12;
                currentAq = 20;
                maxAq = 20;
                lM.UpdateLifeBar(currentHealth, maxHealth);
                lM.UpdateEmptyBar(currentExtraHealth, maxExtraHealth);
                lM.UpdateAquathystBar(currentAq, maxAq);
                davidAura.SetActive(false);
            }

        }
    }

    public void TakeDamage(float _damage)
    {
        if (isDead)
        {
            return;
        }

        float damage = _damage;

        if (isBlocking == true)
        {
            damage *= blockIndex;

            AudioManager.instance.PlaySFX(hitBlockedSound, transform.position, 0.6f);
        }

        bool dies = false;

        if (isExhausted)
        {
            currentExtraHealth -= damage;
            if(currentExtraHealth <= 0)
            {
                dies = true;
            }
            lM.UpdateEmptyBar(currentExtraHealth, maxExtraHealth);
        }
        else
        {
            currentHealth -= damage;
            if (currentHealth <= 0)
            {
                currentHealth = 0;
                if (currentExtraHealth > 0f)
                {
                    EnterExhaustedMode();
                }
                else
                {
                    dies = true;
                }
            }
            lM.UpdateLifeBar(currentHealth, maxHealth);
        }

        if (dies)
        {
            Die();
        }
        else
        {
            if(!isParrying && !isBlocking)
            {
                animator.SetTrigger("Hit");
            }
            else
            {
                animator.ResetTrigger("Hit");
            }
        }

        attackCollider.SetActive(false);
        animator.ResetTrigger("Attack");
    }

    IEnumerator ParryCoroutine()
    {
        isParrying = true;

        yield return new WaitForSeconds(parryWindow);

        isParrying = false;
        isBlocking = true;
    }

    public void RecoverAq(float _aqAmount)
    {
        if(currentAq >= maxAq)
        {
            return;
        }

        currentAq += _aqAmount;
        if(currentAq >= maxAq)
        {
            currentAq = maxAq;
            if (isExhausted)
            {
                ExitExhaustedMode();
            }
        }

        AudioManager.instance.PlaySFX(getAq, transform.position);
        lM.UpdateAquathystBar(currentAq, maxAq);
    }

    private void EnterExhaustedMode()
    {
        isExhausted = true;
        durationTimerSkill1 = 0f;      // Se cancela el boost de la skill 1 si estaba activo
        currentAq = 0f;
        lM.UpdateAquathystBar(currentAq, maxAq);

        AudioManager.instance.PlaySFX(shatterGlass, transform.position);
        AudioManager.instance.PlayHeartBeat(heartBeat);

        exhaustedCoroutine = StartCoroutine(ExhaustedCoroutine());
    }

    private IEnumerator ExhaustedCoroutine()
    {
        float timer = 0f;
        exhausetedVignette.SetActive(true);

        while (timer < exhaustedDuration)
        {
            timer += Time.deltaTime;
            currentAq = Mathf.Lerp(0f, maxAq, timer / exhaustedDuration);
            lM.UpdateAquathystBar(currentAq, maxAq);
            yield return null;
        }

        ExitExhaustedMode();
    }

    private void ExitExhaustedMode()
    {
        isExhausted = false;
        exhaustedCoroutine = null;

        currentAq = maxAq;
        currentHealth = maxHealth;
        currentExtraHealth = maxExtraHealth;

        exhausetedVignette.SetActive(false);
        AudioManager.instance.StopHeartBeat();
        lM.UpdateAquathystBar(currentAq, maxAq);
        lM.UpdateLifeBar(currentHealth, maxHealth);
        lM.UpdateEmptyBar(currentExtraHealth, maxExtraHealth);
    }

    private void Die()
    {
        isDead = true;
        canMove = false;

        if (exhaustedCoroutine != null)
        {
            StopCoroutine(exhaustedCoroutine);
            exhaustedCoroutine = null;
        }

        animator.SetBool("Death", true);
        AudioManager.instance.PlaySFX(deathSound, transform.position, 0.3f);
        AudioManager.instance.StopHeartBeat();
    }

    public void RespawnEvent() //Llamado por Animation Event al morir
    {
        lM.RespawnOnDeath();
    }

    public void ParrySuccess()
    {
        if (isDead)
        {
            return;
        }

        animator.SetBool("Parry", true);

        attackCollider.SetActive(false);
        StartCoroutine(StopTimeCorroutine());
    }

    private IEnumerator StopTimeCorroutine()
    {
        Time.timeScale = 0;
        yield return new WaitForSecondsRealtime(timeStopParry);
        animator.SetBool("Parry", false);
        Time.timeScale = 1;
    }
}




























