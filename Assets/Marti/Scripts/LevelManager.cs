using UnityEditor;
using UnityEngine;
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
    [SerializeField] private Image aquathystBar;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject controlsPanel;

    //Temporal
    [SerializeField] private bool pause;

    void Start()
    {
        Time.timeScale = 1;
        player = FindAnyObjectByType<PlayerController>();
        camController = FindAnyObjectByType<CameraController>();
        SetCamOnPlayer();
        enemiesList = FindObjectsByType<EnemyController>();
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
}
