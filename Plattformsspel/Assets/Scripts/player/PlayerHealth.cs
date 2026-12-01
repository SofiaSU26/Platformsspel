using UnityEngine;

public class PlayerHealth : MonoBehaviour
{

    [SerializeField] int playerHealth = 5;
    [SerializeField] float invulnerableTime = 1f;
    bool isInvulnerable;
    int startingHealth;
    Collider2D feet;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startingHealth = playerHealth;
        feet = GetComponent<CapsuleCollider2D>();
    }

    public void ResetHealth()
    {
        playerHealth = startingHealth;
    }
    public void ChangeHealth()
    {
        if (playerHealth <= 1)
        {
            FindAnyObjectByType<LevelManager>().RestartScene();
        }
        else if (!isInvulnerable)
        {
            playerHealth--;
            isInvulnerable = true;
            Invoke("CancelInvulnerability", invulnerableTime);
            Debug.Log(playerHealth);
        }
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            FindAnyObjectByType<LevelManager>().RestartScene();
        }
    }
    void CancelInvulnerability()
    {
        isInvulnerable = false;
    }
}
