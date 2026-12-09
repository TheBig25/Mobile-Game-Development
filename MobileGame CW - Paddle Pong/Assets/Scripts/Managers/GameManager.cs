using UnityEngine;

public class GameManager : MonoBehaviour
{
    //High score key for PlayerPrefs
    public const string HighScoreKey = "HighScore";

    public int HighScore => PlayerPrefs.GetInt(HighScoreKey, 0);
    public bool IsNewHighScore { get; private set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SubmitScore(int score)
    {
        IsNewHighScore = score > HighScore;

        if (IsNewHighScore)
        {
            PlayerPrefs.SetInt(HighScoreKey, score);
            //Write to disk incase of error/crash
            PlayerPrefs.Save();
            //Check highscore
            Debug.Log("High score: " + HighScore + " new: " + IsNewHighScore);
        }
    }
}
