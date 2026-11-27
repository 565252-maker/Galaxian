using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class enemyProjectileScript : MonoBehaviour
{
    public Vector2 direction;

    Rigidbody2D rb;
    private BoxCollider2D boxCollider;

    public float speed;

    PlayerScript player;




    public bool dodge;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       


       

        
        rb = GetComponent<Rigidbody2D>();
       
    }

    // Update is called once per frame
    void Update()
    {
        transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(direction.x, direction.y));
        rb.linearVelocity = direction * speed;    
    }

    

    

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == ("Player"))
        {
            player = collision.gameObject.GetComponent<PlayerScript>();
           // player.Death();
        }

       Destroy(gameObject);
    }
}
