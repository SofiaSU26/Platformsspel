using UnityEngine;

public class playerAttack : MonoBehaviour
{
    Collider2D feet;
    Collider2D body;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        feet = GetComponent<CapsuleCollider2D>();
        body = GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (feet.IsTouchingLayers(LayerMask.GetMask("Enemy")) && collision.gameObject.CompareTag("Enemies")) 
        {
            Destroy(collision.gameObject);
        }
        else if (body.IsTouchingLayers(LayerMask.GetMask("Enemy")))
        {
            FindAnyObjectByType<PlayerHealth>().ChangeHealth();
        }
    }
}
