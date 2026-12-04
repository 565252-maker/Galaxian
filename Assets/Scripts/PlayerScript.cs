using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    Animator anim;

    [SerializeField] private ProjectileScript projectilePrefab;
    [SerializeField] private Transform firePoint;

    private ProjectileScript currentProjectile;

    public UIScript uI;

    public enum PlayerState { Alive,Dead}

    public PlayerState currentState;

    Rigidbody2D rb;
    InputAction moveAction;
    InputAction attackAction;

    private Vector2 movement;
    private float speed = 1.8f;
    private float deathTimer;

    public int lives;

    private BoxCollider2D boxCollider;
    private SpriteRenderer sr;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lives = 2;

        sr = GetComponent<SpriteRenderer>();
       boxCollider = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();

        moveAction = InputSystem.actions.FindAction("Move");
        attackAction = InputSystem.actions.FindAction("Attack");

        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if(lives > 3)
        {
            lives = 3;
        }

        switch (currentState)
        {
             case PlayerState.Alive:
                    movement = moveAction.ReadValue<Vector2>();

                    if (attackAction.IsPressed())
                    {
                        if (currentProjectile != null)
                        {
                            currentProjectile.Launch();
                        }
                    }

                    if (currentProjectile == null)
                    {
                        SpawnProjectile();
                    }


                    rb.linearVelocityX = movement.x * speed;
                    break;

             case PlayerState.Dead:
                rb.simulated = false;
                boxCollider.enabled = false;
                deathTimer += Time.deltaTime;

                if(deathTimer > 0.5f)
                {
                    sr.enabled = false;
                    uI.ReadyScreen(1);
                    if(deathTimer > 2)
                    {
                        uI.ReadyScreen(0);
                        Respawn();
                        deathTimer = 0;
                    }
                   
                }
                
                
                break;




        }
    }

    
    public void Die()
    {
        currentState = PlayerState.Dead;
        anim.SetBool("Dead", true);
        AudioManager.instance.PlaySFX(1);
    }

    private void Respawn()
    {
        if(lives >= 1)
        {
            lives -= 1;
            transform.position = new Vector2(0, -3.31f);
            boxCollider.enabled = true;
            rb.simulated = true;
            anim.SetBool("Dead", false);
            currentState = PlayerState.Alive;
            sr.enabled = true;
        }
        else
        {
            uI.Menu();
        }
    }

    public void SpawnProjectile()
    {
        if(currentProjectile != null)
        {
            return;
        }

        currentProjectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation, firePoint);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Enemy" || collision.gameObject.tag == "EnemyProjectile")
        {
            Die();
        }
    }
}
