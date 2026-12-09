using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static GameSettings;

public class OptionsUIManager : MonoBehaviour
{
    [SerializeField] Button controlModeButton;
    [SerializeField] TextMeshProUGUI controlModeLabel;
    [SerializeField] TextMeshProUGUI hapticsLabel;
    [SerializeField] Slider sensitivitySlider;
    [SerializeField] TextMeshProUGUI resetLabel;
    public bool resetReady;

    //Script Reference
    GameManager gameManager;

    void Start()
    {
        GameObject gManager = GameObject.Find("Game Manager");
        gameManager = gManager.GetComponent<GameManager>();

    }

    void OnEnable()
    {
        //Disable option for phones without gyroscope
        if (!SystemInfo.supportsGyroscope)
        {
            GameSettings.Mode = ControlMode.Touch;
            controlModeButton.interactable = false;
        }

        //Prevent accidental data reset
        resetReady = false;
        resetLabel.text = "Reset scores";

        sensitivitySlider.SetValueWithoutNotify(GameSettings.Sensitivity);
        RefreshHapticsLabel();
        RefreshControlLabel();
    }

    //Control scheme toggling
    public void OnControlModePressed()
    {
        GameSettings.Mode = GameSettings.Mode == ControlMode.Touch ? ControlMode.Gyro : ControlMode.Touch;
        RefreshControlLabel();
    }

    void RefreshControlLabel()
    {
        if (!SystemInfo.supportsGyroscope)
        {
            controlModeLabel.text = "You're using TOUCH controls. \nGyro not supported on this device.";
            return;
        }
        controlModeLabel.text = GameSettings.Mode == ControlMode.Gyro ? "You're using GYRO controls!" : "You're using TOUCH controls!";
    }

    //Sensitivity value changing
    public void OnSensitivityChanged(float value) => GameSettings.Sensitivity = value;

    //Device vibration toggle
    public void OnHapticsPressed()
    {
        Debug.Log("Haptics button pressed");
        GameSettings.HapticsOn = !GameSettings.HapticsOn;
        RefreshHapticsLabel();

        //Quick buzz so the player feels what "on" means
        if (GameSettings.HapticsOn)
        {
            Handheld.Vibrate();
        }
    }

    void RefreshHapticsLabel()
    {
        hapticsLabel.text = GameSettings.HapticsOn ? "Device Vibration: On" : "Device Vibration: Off";
    }

    //Reset data
    public void ResetButton()
    {
        if (!resetReady)
        {
            resetReady = true;
            resetLabel.text = "Tap again to delete all High Scores...";
            return;
        }

        PlayerPrefs.DeleteKey(GameManager.HighScoreKey);
        PlayerPrefs.DeleteKey(GameSettings.Sensitivity.ToString());
        PlayerPrefs.Save();

        resetReady = false;
        resetLabel.text = "High Scores erased.";
        
    }

}
