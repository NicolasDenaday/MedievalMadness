using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuManager : MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject controlsPanel;
    public GameObject pauseButtonsPanel;

    private bool isPaused = false;

    void Start()
    {
        pauseMenu.SetActive(false);
        controlsPanel.SetActive(false);
        pauseButtonsPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        pauseMenu.SetActive(isPaused);

        if (isPaused)
        {
            pauseButtonsPanel.SetActive(true);
            controlsPanel.SetActive(false);
        }

        Time.timeScale = isPaused ? 0f : 1f;
    }

    public void ResumeGame()
    {
        isPaused = false;
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ExitGame()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void ShowControls()
    {
        pauseButtonsPanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    public void BackToPauseMenu()
    {
        controlsPanel.SetActive(false);
        pauseButtonsPanel.SetActive(true);
    }
}