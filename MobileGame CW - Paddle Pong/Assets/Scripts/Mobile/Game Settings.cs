using UnityEngine;

public class GameSettings : MonoBehaviour
{
    public enum ControlMode
    {
        Touch,
        Gyro
    }

    const string ControlModeKey = "ControlMode";
    const string SensitivityKey = "GyroSensitivity";
    const string HapticsKey = "HapticsOn";

    public static ControlMode Mode
    {
        get => (ControlMode)PlayerPrefs.GetInt(ControlModeKey, 0);
        set { PlayerPrefs.SetInt(ControlModeKey, (int)value); PlayerPrefs.Save(); }
    }

    public static float Sensitivity
    {
        get => PlayerPrefs.GetFloat(SensitivityKey, 1f);
        set { PlayerPrefs.SetFloat(SensitivityKey, value); PlayerPrefs.Save(); }
    }

    public static bool HapticsOn
    {
        get => PlayerPrefs.GetInt(HapticsKey, 1) == 1;
        set { PlayerPrefs.SetInt(HapticsKey, value ? 1 : 0); PlayerPrefs.Save(); }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


}
