using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject controlsPanel;

    void Start()
    {
        Time.timeScale = 1;
        CheckPointManager.instance.lastCheckpointIndex = 0;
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
}
