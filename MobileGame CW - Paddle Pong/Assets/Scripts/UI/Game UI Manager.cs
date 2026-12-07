using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class GameUIManager : MonoBehaviour
{
    [Header("Script References")]
    PlayerManager playerManager;
    PlayerHealth PlayerHealth;


    [Header("UI Elements")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI finalScoreText;

    [Header("UI Objects")]
    public GameObject mainGameUI;
    public GameObject loseMenu;
    public GameObject pauseMenu;


    [Header("Menu States")]
    private bool loseMenuActive = false;
    public bool gamePaused = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Player finding
        GameObject player = GameObject.Find("Player");
        playerManager = player.GetComponent<PlayerManager>();
        PlayerHealth = playerManager.GetComponent<PlayerHealth>();

        //Menu state
        gamePaused = false;
    }

    // Update is called once per frame
    void Update()
    {
        //Score Text
        if (playerManager != null)
        {
            scoreText.text = "Score: " + playerManager.playerScore.ToString();
        }

        //Game Over Score Text
        finalScoreText.text = "Final Score: " + playerManager.playerScore.ToString();

        //Lose Screen
        if (!loseMenuActive && PlayerHealth.currentHealth <= 0)
        {
            loseMenuActive = true;
            ActivateLoseMenu();
        }


        //Pause Menu
        if (gamePaused == true)
        {
            if (Input.GetButtonDown("Cancel"))
            {
                ContinueGame();
            }
        }
    }

    public void RecentrePlayer()
    {
        if (playerManager != null)
        {
            playerManager.transform.position = new Vector3(playerManager.transform.position.x, 0f, playerManager.transform.position.z);
        }
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        playerManager.canMove = false;
        mainGameUI.SetActive(false);
        pauseMenu.SetActive(true);
        gamePaused = true;
    }

    public void ActivateLoseMenu()
    {
        Time.timeScale = 0f;
        playerManager.canMove = false;
        loseMenu.SetActive(true);
        mainGameUI.SetActive(false);
        gamePaused = true;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        playerManager.canMove = true;
        Time.timeScale = 1f;
    }

    public void ContinueGame()
    {
        //Unpause game
        gamePaused = false;
        playerManager.canMove = true;
        pauseMenu.SetActive(false);
        mainGameUI.SetActive(true);
        Time.timeScale = 1f;
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("Title Screen");
    }
}
