using UnityEngine;
using UnityEngine.SceneManagement;

public class gameManager : MonoBehaviour
{
    public float coinsTowinInPercent = 100f;
    public GameObject coinspercent;
    public GameObject GameOverMenu;
    public GameObject GameWinMenu;

    private int totalCoins;
    private int coinstowin;

    void Start()
    {
        Time.timeScale = 1f;

        totalCoins = coinspercent.transform.childCount;

        coinstowin = Mathf.CeilToInt(
            totalCoins * coinsTowinInPercent / 100f
        );

        GameOverMenu.SetActive(false);
        GameWinMenu.SetActive(false);

        Debug.Log("Total Coins = " + totalCoins);
        Debug.Log("Coins Needed To Win = " + coinstowin);
    }

    public void GameWin(int collectedCoins)
    {
        if (collectedCoins >= coinstowin)
        {
            GameWinMenu.SetActive(true);
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;
        }
    }

    public void GameOver()
    {
        GameOverMenu.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}