using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject controlsPanel;

    [Header("Audio")]
    [SerializeField] private AudioClip ambience;
    [SerializeField] private float ambienceVolume = 0.2f;
    [SerializeField] private AudioClip music;
    [SerializeField] private float musicVolume = 0.2f;

    [SerializeField] private AudioClip buttonHover;
    [SerializeField] private AudioClip buttonClick;

    void Start()
    {
        Time.timeScale = 1;
        CheckPointManager.instance.lastCheckpointIndex = 0;
        AudioManager.instance.PlayAmbience(ambience, ambienceVolume);
        AudioManager.instance.PlayMusic(music, musicVolume);

    }

    public void PlayGame()
    {
        SceneManager.LoadScene("MainScene");
    }

    public void OpenControls()
    {
        if (controlsPanel.activeSelf)
        {
            controlsPanel.SetActive(false);
            mainPanel.SetActive(true);
        }
        else
        {
            controlsPanel.SetActive(true);
            mainPanel.SetActive(false);
        }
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
