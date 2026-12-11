using UnityEngine;

public class ProjectileScript : MonoBehaviour
{
    LayerMask enemyLayerMask;

    Rigidbody2D rb;
    private BoxCollider2D boxCollider;

    public float speed;

    EnemyScript enemy;
    

    

    public bool dodge;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dodge = false;
       

        enemyLayerMask = LayerMask.GetMask("Enemy");

        speed = 0;
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        boxCollider.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.parent == null)
        {
            rb.linearVelocity = Vector2.up * speed;
        }
        
        if(transform.position.y > -1 && transform.position.y < 0)
        {
            if (!ExtendedRayCollisionCheck(0.01f, 0, Vector2.up) && !ExtendedRayCollisionCheck(-0.01f, 0, Vector2.up))
            {
               
                dodge = true;
            }
        }
    }

    public void Launch()
    {
        if(speed == 0)
        {
            AudioManager.instance.PlaySFX(0);
        }
        speed = 7;
        transform.SetParent(null);
        rb.bodyType = RigidbodyType2D.Dynamic;
        boxCollider.enabled = true;
        
    }

    private bool ExtendedRayCollisionCheck(float xoffs, float yoffs, Vector2 direction)
    {

        float rayLength = 4f;
        bool hitSomething = false;

        Vector3 offset = new Vector3(xoffs, yoffs, 0);

        RaycastHit2D hit;

        hit = Physics2D.Raycast(transform.position + offset, direction, rayLength, enemyLayerMask);

        Color hitColor = Color.white;


        if (hit.collider != null)
        {
            hitColor = Color.green;
            hitSomething = true;
        }

        Debug.DrawRay(transform.position + offset, direction * rayLength, hitColor);

        return hitSomething;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == ("Enemy"))
        {
           enemy = collision.gameObject.GetComponent<EnemyScript>();
           enemy.Death();
        }

        Destroy(gameObject);
    }
}
