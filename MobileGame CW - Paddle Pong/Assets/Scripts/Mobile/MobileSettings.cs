using Unity.VisualScripting;
using UnityEngine;

public class MobileSettings : MonoBehaviour
{
    public static int targetFrameRate = 60;

    public GameUIManager gameUIManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.targetFrameRate = targetFrameRate;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //Pause application when the app is paused or resumed
    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            if (gameUIManager.loseMenu.activeSelf == false && gameUIManager.pauseMenu.activeSelf == false)
            {
                gameUIManager.PauseGame();

            }
        }
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            if (gameUIManager.loseMenu.activeSelf == false && gameUIManager.pauseMenu.activeSelf == false)
            { 
                gameUIManager.PauseGame();
            }
        }
    }


}
