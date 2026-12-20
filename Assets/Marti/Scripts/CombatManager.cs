using System.Collections;
using UnityEngine;

public class CombatManager : MonoBehaviour
{
    [Header("Opciones del combate")]
    [Tooltip("Si es true, el combate NO empieza al entrar el jugador, sino cuando termina un DialogueTrigger que tenga asignado este CombatManager.")]
    public bool hasDialogue;
    [Tooltip("Si es true, al empezar el combate se spawnean enemigos a lo largo del tiempo.")]
    public bool hasEnemySpawner;
    [Tooltip("Si es true, se hace un paneo de cámara y el combate empieza cuando la cámara vuelve al jugador.")]
    public bool hasCameraPan;

    [Header("Camera pan")]
    [SerializeField] private Transform enemiesCameraPosition;
    [SerializeField] private float camPanTime;

    [Header("Enemy spawner")]
    [SerializeField] private Transform[] spawnPositions;   // Se elige una al azar para cada enemigo
    [SerializeField] private GameObject[] enemiesToSpawn;  // Se spawnean en orden
    [SerializeField] private float timeBetweenSpawns = 2f;
    [SerializeField] private float initialSpawnDelay = 0f;

    private CameraController camController;
    private LevelManager lM;
    private PlayerController player;
    private bool combatStarted;
    private bool panStarted; // La cámara ya está en los enemigos esperando a que termine el diálogo

    void Start()
    {
        camController = FindAnyObjectByType<CameraController>();
        lM = FindAnyObjectByType<LevelManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        player = other.GetComponent<PlayerController>();

        // Si hay diálogo previo, el combate lo inicia el DialogueTrigger al terminar
        if (hasDialogue)
        {
            // Con paneo, la cámara se va a los enemigos y se queda ahí hasta que termine el diálogo
            if (hasCameraPan && !panStarted && !combatStarted)
            {
                panStarted = true;
                camController.SetTarget(enemiesCameraPosition);
            }
            return;
        }

        StartCombat();
    }

    // Público para que lo pueda llamar el DialogueTrigger
    public void StartCombat()
    {
        if (combatStarted) return;
        combatStarted = true;

        if (player == null) player = FindAnyObjectByType<PlayerController>();

        // Desactivamos el collider para que no se vuelva a disparar.
        // No desactivamos el GameObject porque pararía las corrutinas (spawner).
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        StartCoroutine(CombatRoutine());
    }

    private IEnumerator CombatRoutine()
    {
        if (hasCameraPan)
        {
            if (hasDialogue)
            {
                // La cámara ya estaba en los enemigos desde que entró el jugador:
                // al terminar el diálogo vuelve al player y empieza el combate
                if (panStarted) lM.SetCamOnPlayer();
            }
            else
            {
                yield return StartCoroutine(CameraPan());
            }
        }

        // El combate empieza aquí (tras el paneo, si lo había)
        if (hasEnemySpawner)
        {
            StartCoroutine(SpawnEnemies());
        }
    }

    private IEnumerator CameraPan()
    {
        camController.SetTarget(enemiesCameraPosition);
        yield return new WaitForSeconds(camPanTime);
        lM.SetCamOnPlayer();
    }

    private IEnumerator SpawnEnemies()
    {
        if (spawnPositions == null || spawnPositions.Length == 0 ||
            enemiesToSpawn == null || enemiesToSpawn.Length == 0)
        {
            Debug.LogWarning("CombatManager: faltan posiciones de spawn o enemigos que spawnear.", this);
            yield break;
        }

        if (initialSpawnDelay > 0f) yield return new WaitForSeconds(initialSpawnDelay);

        for (int i = 0; i < enemiesToSpawn.Length; i++)
        {
            Transform spawnPoint = spawnPositions[Random.Range(0, spawnPositions.Length)];
            GameObject enemyClone =  Instantiate(enemiesToSpawn[i], spawnPoint.position, Quaternion.identity);
            enemyClone.GetComponent<EnemyController>().player = FindAnyObjectByType<PlayerController>().gameObject;
            enemyClone.GetComponent<EnemyController>().DetectPlayer();

            if (i < enemiesToSpawn.Length - 1)
                yield return new WaitForSeconds(timeBetweenSpawns);
        }
    }
}