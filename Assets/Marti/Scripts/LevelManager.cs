using System.Xml.Serialization;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{

    [SerializeField] private Transform CamTarget;
    private PlayerController player;
    private CameraController camController;

    [Header("Enemies")]
    [SerializeField] private EnemyController[] enemiesList;
    [HideInInspector] public float meleeEnemiesAttacking;
    [HideInInspector] public float rangedEnemiesAttacking;
    public float maxMeleeEnemiesAttacking;
    public float maxRangedEnemiesAttacking;

    [Header("UI")]
    [SerializeField] private Image lifeBar;
    [SerializeField] private Image emptyLifeBar;
    [SerializeField] private Image aquathystBar;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject controlsPanel;

    [Header("Audio")]
    [SerializeField] private AudioClip ambience;
    [SerializeField] private float ambienceVolume = 0.2f;
    [SerializeField] public AudioClip combatMusic;
    [SerializeField] public float combatMusicVolume = 0.5f;

    [SerializeField] private AudioClip buttonHover;
    [SerializeField] private AudioClip buttonClick;

    [Header("CheckPoints")]
    [SerializeField] private Transform[] checkpoints;

    //Temporal
    [SerializeField] private bool pause;

    void Start()
    {
        Time.timeScale = 1;
        player = FindAnyObjectByType<PlayerController>();
        camController = FindAnyObjectByType<CameraController>();
        SetCamOnPlayer();
        enemiesList = FindObjectsByType<EnemyController>();

        if(CheckPointManager.instance.lastCheckpointIndex > 0)
        {
            RepositionPlayer(CheckPointManager.instance.lastCheckpointIndex - 1);
        }

        AudioManager.instance.PlayAmbience(ambience, ambienceVolume);
        AudioManager.instance.StopMusic();

    }

    void Update()
    {
        if (pause)
        {
            PauseGame();
            pause = false;
        }
    }

    public void SetCamOnPlayer()
    {
        camController.SetTarget(CamTarget);
    }

    public void UpdateLifeBar(float life, float maxLife)
    {
        lifeBar.fillAmount = life / maxLife;
    }

    public void UpdateAquathystBar(float aquathyst, float maxAquathyst)
    {
        aquathystBar.fillAmount = aquathyst / maxAquathyst;
    }

    public void UpdateEmptyBar(float emptyLife, float maxEmptyLife)
    {
        emptyLifeBar.fillAmount = emptyLife / maxEmptyLife;
    }

    public void RepositionPlayer(int _checkpointID)
    {
        player.transform.position = checkpoints[_checkpointID].position;
    }

    public void RespawnOnDeath()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void PauseGame()
    {
        if (pausePanel.activeSelf)
        {
            pausePanel.SetActive(false);
            controlsPanel.SetActive(false);
            Time.timeScale = 1;
        }
        else
        {
            pausePanel.SetActive(true);
            controlsPanel.SetActive(false);
            Time.timeScale = 0;
        }
    }

    public void OpenControls()
    {
        if (controlsPanel.activeSelf)
        {
            controlsPanel.SetActive(false);
            pausePanel.SetActive(true);
        }
        else
        {
            controlsPanel.SetActive(true);
            pausePanel.SetActive(false);
        }
    }

    public void OpenMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void ExitGame()
    {
        #if UNITY_EDITOR
                EditorApplication.isPlaying = false;
        #else
                Application.Quit();
        #endif  
    }

    public void buttonHoverSound()
    {
        AudioManager.instance.PlaySFX(buttonHover, Camera.main.transform.position, 0.2f);
    }

    public void buttonClickSound()
    {
        AudioManager.instance.PlaySFX(buttonClick, Camera.main.transform.position);
    }
}
