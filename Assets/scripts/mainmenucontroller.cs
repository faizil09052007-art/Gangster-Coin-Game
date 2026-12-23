using UnityEngine;
using UnityEngine.SceneManagement;

public class mainmenucontroller : MonoBehaviour
{
    public GameObject instructionsMenu;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        instructionsMenu.SetActive(false);
    }
    public void playGame()
    {
    SceneManager.LoadScene(1);
    }
    public void quitGame()
    {
        Application.Quit();
    }
    public void OpenInstructions()
    {
        instructionsMenu.SetActive(true);
    }
    public void BackToMainMenu()
    {
        instructionsMenu.SetActive(false);
    }
}
