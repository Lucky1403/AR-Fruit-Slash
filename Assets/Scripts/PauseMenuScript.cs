using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuScript : MonoBehaviour
{
    public GameObject pauseMenuPanel; // Reference to the pause menu panel
    public void ApplicationQuit() //Function to quit the application
    {
        Application.Quit();
    }

    public void LoadMainMenu() //Function to load the main menu scene
    {
        SceneManager.LoadScene(0); // Because the main menu scene is at index 0
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(1); //Because the game scene is at index 1; 
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f; // Resumes the game by setting time scale back to normal
        pauseMenuPanel.SetActive(false); // Hides the pause menu
    }
}
