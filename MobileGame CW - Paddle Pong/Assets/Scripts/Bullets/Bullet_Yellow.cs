using UnityEngine;

public class Bullet_Yellow : MonoBehaviour
{
    public float bulletSpeed = 10;
    private Rigidbody2D rb;
    private int direction = -1;
    public int vibrateDurationMS = 100; //Milliseconds

    private PlayerHealth playerHealth;

    //Start is called before the first frame update
    void Start()
    {
        GameObject player = GameObject.Find("Player");
        playerHealth = player.GetComponent<PlayerHealth>();

        rb = GetComponent<Rigidbody2D>();
    }

    //Update is called once per frame
    void Update()
    {
        rb.linearVelocityX = direction * bulletSpeed;
    }

    //Change direction when colliding with player
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            direction = 1;
            Handheld.Vibrate();
        }

        if (collision.gameObject.CompareTag("Hitplane"))
        {
            playerHealth.PlayerTakeDamage(1);
        }
    }

    //Ignore bullets colliding with each other
    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            Physics2D.IgnoreCollision(collision.collider, GetComponent<Collider2D>());
        }

        if (collision.gameObject.CompareTag("Hitplane"))
        {
            Destroy(gameObject);
        }

    }




    //Destroy off screen
    /*
    void OnBecameInvisible()
    {       
        Destroy(gameObject);
    }
    */
}