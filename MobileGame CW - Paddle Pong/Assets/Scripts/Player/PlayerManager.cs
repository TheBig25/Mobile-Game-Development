using UnityEngine;
using UnityEngine.InputSystem;
using static GameSettings;

public class PlayerManager : MonoBehaviour
{
    // Player Variables
    [Header("Player Variables")]
    [SerializeField] int moveSpeed;
    [SerializeField] float topBound;
    [SerializeField] float bottomBound;
    [SerializeField] public bool canMove;

    [SerializeField] public int playerScore;
    public float TopBound => topBound;
    public float BottomBound => bottomBound;


    Vector2 lastTouchPosition;
    bool isDragging;

    private void Awake()
    {
        playerScore = 0;
    }

    void Start()
    {
        canMove = true;
    }

    void Update()
    {

        if (canMove == true)
        {
            HandleTouchMovement();
            ClampPosition();

        #if UNITY_EDITOR
            KeyboardMovement();
        #endif
        }
    }

    void HandleTouchMovement()
    {
        //Disable touch controls if Gyro enabled
        if (GameSettings.Mode == ControlMode.Gyro) return;

        //Get the current touch input
        Pointer pointer = Pointer.current;
        if (pointer == null) return;

        //Start dragging
        if (pointer.press.wasPressedThisFrame)
        {
            lastTouchPosition = pointer.position.ReadValue();
            isDragging = true;
            return;
        }

        //Stop dragging
        if (!pointer.press.isPressed)
        {
            isDragging = false;
            return;
        }

        if (!isDragging)
        {
            return;
        }   
            

        Camera mainCamera = Camera.main;
        if (mainCamera == null) return;

        //Get the current touch position and convert it to world space
        Vector2 touchPosition = pointer.position.ReadValue();
        float cameraDistance = Mathf.Abs(transform.position.z - mainCamera.transform.position.z);

        //Convert the touch position from screen to world space
        Vector3 previousWorldPosition = mainCamera.ScreenToWorldPoint(new Vector3(lastTouchPosition.x, lastTouchPosition.y, cameraDistance));
        Vector3 currentWorldPosition = mainCamera.ScreenToWorldPoint(new Vector3(touchPosition.x, touchPosition.y, cameraDistance));

        //Move player
        float verticalMovement = currentWorldPosition.y - previousWorldPosition.y;
        transform.position += new Vector3(0f, verticalMovement, 0f);
        lastTouchPosition = touchPosition;
    }

    void ClampPosition()
    {
        //Stop player from going out of bounds
        Vector3 position = transform.position;
        position.y = Mathf.Clamp(position.y, bottomBound, topBound);
        transform.position = position;
    }

    void KeyboardMovement()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        float verticalInput = 0f;
        if (keyboard.upArrowKey.isPressed || keyboard.wKey.isPressed) {verticalInput += 1f;}
        if (keyboard.downArrowKey.isPressed || keyboard.sKey.isPressed) {verticalInput -= 1f;}

        transform.position += new Vector3(0f, verticalInput * moveSpeed * Time.deltaTime, 0f);
    }

    //When bullet hits player, add to score
    public void AddScore(int scoreToAdd)
    {
        playerScore += scoreToAdd;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            AddScore(100);
            //Vibrate on collision if haptics enabled
            if (GameSettings.HapticsOn)
            {
                Handheld.Vibrate();
            }
                
        }
    }
}