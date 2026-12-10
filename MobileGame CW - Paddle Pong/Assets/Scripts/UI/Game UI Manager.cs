using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameUIManager : MonoBehaviour
{
    [Header("Script References")]
    PlayerManager playerManager;
    PlayerHealth PlayerHealth;
    GameManager gameManager;
    DifficultyManager difficultyManager;

    [Header("UI Elements")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI healthText;

    //Score Text
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI lastHighScoreText;
    public TextMeshProUGUI newHighScoreText;
    public TextMeshProUGUI levelText;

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
        //Object finding
        GameObject player = GameObject.Find("Player");
        playerManager = player.GetComponent<PlayerManager>();
        PlayerHealth = playerManager.GetComponent<PlayerHealth>();

        GameObject gManager = GameObject.Find("Game Manager");
        gameManager = gManager.GetComponent<GameManager>();
        difficultyManager = gManager.GetComponent<DifficultyManager>();

        newHighScoreText.gameObject.SetActive(false);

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

        if(difficultyManager != null)
        {
            levelText.text = "Level: " + difficultyManager.currentLevel.ToString();
        }
        if(difficultyManager.currentLevel >= 8)
        {
            levelText.text = "Level: MAX";
        }

        //Last High Score Text
        lastHighScoreText.text = "High Score: " + PlayerPrefs.GetInt("HighScore", 0).ToString();

        //Lose Screen
        if (!loseMenuActive && PlayerHealth.currentHealth <= 0)
        {
            loseMenuActive = true;
            ActivateLoseMenu();
        }


        //Pause Menu
        if (gamePaused && !loseMenuActive && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            ContinueGame();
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

        gameManager.SubmitScore(playerManager.playerScore);

        //Game Over Score Text
        finalScoreText.text = "Final Score: " + playerManager.playerScore.ToString();

        newHighScoreText.gameObject.SetActive(gameManager.IsNewHighScore);

        //Activate Lose Menu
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
        Time.timeScale = 1f;
        SceneManager.LoadScene("Title Screen");
    }
}
