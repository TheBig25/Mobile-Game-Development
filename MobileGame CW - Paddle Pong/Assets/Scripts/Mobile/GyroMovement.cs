using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using static GameSettings;

public class GyroMovement : MonoBehaviour
{
    enum TiltAxis { X, Y, Z }

    [Header("GyroTuning")]
    //Where is tilt read from?
    [SerializeField] TiltAxis axis = TiltAxis.Z;

    //Inverted controls
    [SerializeField] bool invert;                    

    //Fine tuning
    [SerializeField] float comfortableTilt = 0.5f;
    [SerializeField] float deadZone = 0.02f;
    [SerializeField] float smoothing = 12f;
    [SerializeField] float settleTime = 0.75f;   //seconds at the start of a run while your grip counts as "centre"
    float settleTimer;

    [Header("Optional debug")]
    [SerializeField] TextMeshProUGUI debugText; //

    PlayerManager player;
    InputDevice sensor;                              
    float offset;                                    


    void Awake()
    {
        player = GetComponent<PlayerManager>();
    }

    void OnEnable()
    {
        if (Accelerometer.current != null)
        {
            sensor = Accelerometer.current;
        }
        else if (GravitySensor.current != null)
        {
            sensor = GravitySensor.current;
        }
        else
        {
            sensor = null;
        }

        //Not in gyro mode, or no suitable sensor: do nothing
        if (sensor == null || GameSettings.Mode != ControlMode.Gyro)
        {
            #if UNITY_EDITOR
            if (debugText != null)
            {
                debugText.text = "gyro OFF\nsensor found: " + (sensor != null) + "  mode: " + GameSettings.Mode;
            }
            #endif
            enabled = false;
            return;
        }

        //Start the player in the middle and let the grip settle
        Vector3 start = transform.position;
        start.y = (player.BottomBound + player.TopBound) * 0.5f;
        transform.position = start;
        settleTimer = settleTime;
    }

    void OnDisable()
    {
        if (sensor != null)
        {
            InputSystem.DisableDevice(sensor);
        }
    }

    //Recentre after continuine
    public void Recentre()
    {
        offset = TiltFrom(ReadGravity());
        settleTimer = 0f;
    }

    //Call after resuming from pause, to let the grip settle again
    public void RecentreAfterDelay()
    {
        settleTimer = settleTime;
    }

    //Unit-length gravity direction, so a tilt reads as sin(angle) whatever units the sensor uses
    Vector3 ReadGravity()
    {
        Vector3 g = Vector3.zero;

        if (sensor is GravitySensor gravitySensor)
        {
            g = gravitySensor.gravity.ReadValue();
        }
        else if (sensor is Accelerometer accelerometer)
        {
            g = accelerometer.acceleration.ReadValue();
        }

        return g.sqrMagnitude > 0.0001f ? g.normalized : g;
    }

    float TiltFrom(Vector3 g)
    {
        float value = axis == TiltAxis.X ? g.x : (axis == TiltAxis.Y ? g.y : g.z);
        return invert ? -value : value;
    }

    void Update()
    {
        Vector3 g = ReadGravity();

        //Enable sensor if its disabled
        if (sensor != null && !sensor.enabled)
        {
            InputSystem.EnableDevice(sensor);
        }

        //Debug text
        if (debugText != null)
        {
            debugText.text = (sensor != null ? sensor.GetType().Name + " on =" + sensor.enabled : "no sensor")
               + "  x " + g.x.ToString("F2") + "  y " + g.y.ToString("F2") + "  z " + g.z.ToString("F2");
        }

        //
        float raw = TiltFrom(g);

        //While settling, keep adopting the current pose as "centre"
        if (settleTimer > 0f)
        {
            settleTimer -= Time.unscaledDeltaTime;
            offset = raw;
        }

        //Stop on pause/gameover
        if (player == null || !player.canMove)
        {
            return;
        }

        float tilt = raw - offset;
        if (Mathf.Abs(tilt) < deadZone)
        {
            tilt = 0f;
        }

        //Smaller tilts with higher sensitivity
        float range = comfortableTilt / Mathf.Max(0.1f, GameSettings.Sensitivity);
        float normalised = Mathf.Clamp(tilt / range, -1f, 1f);

        if (debugText != null)
        {
            debugText.text += "\nsens " + GameSettings.Sensitivity.ToString("F1")
                            + "  tilt " + tilt.ToString("F2")
                            + "  norm " + normalised.ToString("F2");
        }

        float targetY = Mathf.Lerp(player.BottomBound, player.TopBound, (normalised + 1f) * 0.5f);

        Vector3 position = transform.position;
        position.y = Mathf.Lerp(position.y, targetY, 1f - Mathf.Exp(-smoothing * Time.deltaTime));
        transform.position = position;
    }
}