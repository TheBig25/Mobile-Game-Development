using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    PlayerManager playerManager;
    BulletSpawner bulletSpawner;

    public int currentLevel = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentLevel = 1;

        GameObject player = GameObject.Find("Player");
        playerManager = player.GetComponent<PlayerManager>();

        GameObject spawner = GameObject.Find("Bullet Spawner");
        bulletSpawner = spawner.GetComponent<BulletSpawner>();
    }

    // Update is called once per frame
    void Update()
    {
        switch (playerManager.playerScore)
        {
            case 0:
                currentLevel = 1;
                bulletSpawner.spawnInterval = 3f;
                break;
            case 500:
                currentLevel = 2;
                bulletSpawner.spawnInterval = 2.5f;
                break;
            case 1000:
                currentLevel = 3;
                bulletSpawner.spawnInterval = 2f;
                break;
            case 2000:
                currentLevel = 4;
                bulletSpawner.spawnInterval = 1.5f;
                break;
            case 5000:
                currentLevel = 5;
                bulletSpawner.spawnInterval = 1.25f;
                break;
            case 9500:
                currentLevel = 6;
                bulletSpawner.spawnInterval = 1f;
                break;
            case 11700:
                currentLevel = 7;
                bulletSpawner.spawnInterval = 0.75f;
                break;
            case 15000:
                currentLevel = 8;
                bulletSpawner.spawnInterval = 0.5f;
                break;
            case 20000:
                currentLevel = 9;
                bulletSpawner.spawnInterval = 0.25f;
                break;
            default:
                break;
        }
    }
}
