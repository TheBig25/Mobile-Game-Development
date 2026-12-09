using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Properties")]
    [SerializeField] private float startingHealth;
    [SerializeField] public float currentHealth;

    [Header("Player Status")]
    public bool gameOver;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = startingHealth;
    }

    // Update is called once per frame
    void Update()
    {
        //Limit health
        currentHealth = Mathf.Clamp(currentHealth, 0, startingHealth);

        DebugHealthOptions();

    }

    public void PlayerTakeDamage(float _damage)
    {
        currentHealth = Mathf.Clamp(currentHealth - _damage, 0, startingHealth);
    }

    void DebugHealthOptions()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (keyboard.oKey.isPressed)
        {
            PlayerTakeDamage(1);
        }
    }
}
