using System.Net;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.U2D;

public class EnemyScript : MonoBehaviour
{
    Animator anim;
   
    Vector3 currentPos, nextPos;

    Vector2 direction2 = Vector2.zero;

    private bool teleported = false;

    public Vector2 formationSlotOffset;
    public Vector2 escortOffset;
    public Transform gridRoot;
    public Transform firePoint;

    [HideInInspector] public int numOfEscorts;

    private GridManager gridManager;
   
    private enemyProjectileScript proj;

    [SerializeField] private enemyProjectileScript enemyProjectilePrefab;

    public enum EnemyType { Blue, Purple, Red, Flagship}
    public enum EnemyState { Formation, Diving, Escorting, Returning, Dead}

    public EnemyType type;
    public float returnSpeed = 0.6f;
    public float purpleMoveSpeed = 6f;
    public float purpleTurnSpeed = 160f;

    private Vector2 returnPosition = new Vector2(0,7);
    [HideInInspector] public EnemyScript flagship;
    [HideInInspector] public EnemyScript red1,red2;

    private float deathAnimTimer;
    private float t = 0f;
    private float shotTimer = 0;

    bool playerRight;
    bool hasShot = false;
    

    Transform player;
    

    float moveSpeed = 2.5f;
    float xValue = 8, yValue = 4;

    int i = 0;

    [HideInInspector] public float distanceFromFlag;

    [HideInInspector] public EnemyState currentState = EnemyState.Formation;

    private Vector2 p0, p1, p2, p3;

    private void Start()
    {
        gridManager = gridRoot.GetComponent<GridManager>();
        

        if(type == EnemyType.Blue)
        {
            moveSpeed = 2.5f;
            xValue = 8;
            yValue = 4;
        }
        if (type == EnemyType.Purple)
        {
            moveSpeed = 3.3f;
            xValue = 6;
            yValue = 4;
        }

        anim = GetComponent<Animator>();

        
    }

    private void Update()
    {
      
        player = GameObject.FindGameObjectWithTag("Player").transform;

        switch (currentState)
        {
            case EnemyState.Formation:
                transform.rotation = Quaternion.identity;

                transform.position = (Vector2)gridRoot.position + formationSlotOffset;
                p0 = transform.position;     
                if(player.position.x > transform.position.x)
                {
                    p1 = p0 + new Vector2(xValue, -yValue);
                    playerRight = true;
                }
                else
                {
                    p1 = p0 + new Vector2(-xValue, -yValue);
                    playerRight = false;
                }


                break;

            case EnemyState.Diving:
               
                if(type == EnemyType.Flagship)
                {

                }
                if (playerRight)
                {
                    p2 = p3 + new Vector2(-xValue, yValue);
                   
                }
                else
                {
                    p2 = p3 + new Vector2(xValue, yValue);
                    
                }

                if (transform.position.y > -1)
                {
                    p3 = player.position + new Vector3(0, -2f, 0);
                }
 
                if(t >= 1f)
                {
                    t = 1f;
                    if (transform.position.y <= p3.y)
                    {
                        
                        
                        t = 0;
                        hasShot = false;
                        currentState = EnemyState.Returning;
                       
                      
                    }
                    
                    
                }
                  
                currentPos = CalculateBezierPoint(t, p0, p1, p2, p3);
                nextPos = CalculateBezierPoint(Mathf.Min(t + 0.01f, 1f), p0, p1, p2, p3);
                float segmentLength = Vector2.Distance(currentPos, nextPos);

                // Adjust t increment so the enemy moves at a constant 'moveSpeed'
                if (segmentLength > 0.0001f)
                {
                    t += (moveSpeed * Time.deltaTime) / (segmentLength / 0.01f);
                }

                transform.position = currentPos;

                Vector3 direction = (nextPos - currentPos).normalized;
                if (direction != Vector3.zero)
                {
                    transform.up = direction;
                }

                if(transform.position.y <= 1f)
                {


                    if (!hasShot)
                    {
                        shotTimer += Time.deltaTime;
                        if (shotTimer > 0.3f && i < 2)
                        {

                            Shoot();
                            i++;
                            shotTimer = 0;

                        }
                        if (i == 2)
                        {
                            if (type != EnemyType.Purple)
                            {
                                hasShot = true;
                                i = 0;
                            }
                            
                        }
                    }    
                }
                if(transform.position.y <= -1.5)
                {
                    if (!hasShot)
                    {
                       
                        Shoot();
                        
                        hasShot = true;
                        i = 0;
                    }
                }

                

                break;

            case EnemyState.Escorting:               

                if(flagship != null)
                {
                    transform.position = (Vector2)flagship.transform.position + escortOffset;
                }
                else
                {
                    transform.position += Vector3.down * 0.005f;
                    if(transform.position.y < -5)
                    {
                        currentState = EnemyState.Returning;
                    }
                    
                }


                if (transform.position.y <= -5)
                {
                    hasShot = false;
                    currentState = EnemyState.Returning;
                }

                if (transform.position.y <= 1f)
                {


                    if (!hasShot)
                    {
                        shotTimer += Time.deltaTime;
                        if (shotTimer > 0.3f && i < 2)
                        {

                            Shoot();
                            i++;
                            shotTimer = 0;

                        }
                        if (i == 2)
                        {
                            if (type != EnemyType.Purple)
                            {
                                hasShot = true;
                                i = 0;
                            }

                        }
                    }
                }

                break;

            case EnemyState.Returning:
                
                if (!teleported)
                {
                    transform.position = new Vector2(0, 7);
                    teleported = true;
                }
                
               
                
                direction2 = ((Vector2)gridRoot.position + formationSlotOffset) - returnPosition;
                transform.rotation = Quaternion.Euler(0,0,Mathf.Atan2(direction2.y, direction2.x) * Mathf.Rad2Deg);

                transform.position += new Vector3(direction2.x,direction2.y,0  ) * returnSpeed * Time.deltaTime;

                if(transform.position.y <= (gridRoot.position.y + formationSlotOffset.y))
                {
                    teleported = false;
                    
                    currentState = EnemyState.Formation;
                }
               
                break;

            case EnemyState.Dead:
                deathAnimTimer += Time.deltaTime;
                if(deathAnimTimer > 0.4f)
                {
                    gridManager.RemoveEnemy(this);
                    Destroy(gameObject);
                }
                break;
        }
    }

    private void Shoot()
    {

        proj = Instantiate(enemyProjectilePrefab, firePoint.position, firePoint.rotation);
        if (player.position.x > transform.position.x)
        {
            proj.direction = new Vector2(1, -4);
        }
        else
        {
            proj.direction = new Vector2(-1, -4);
        }
    }
    
    private Vector3 CalculateBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
    {
        float u = 1f - t;
        float tt = t * t;
        float uu = u * u;
        float uuu = uu * u;
        float ttt = tt * t;

        Vector3 point = uuu * p0;          // (1-t)^3 * P0
        point += 3f * uu * t * p1;         // 3(1-t)^2 * t * P1
        point += 3f * u * tt * p2;         // 3(1-t) * t^2 * P2
        point += ttt * p3;                 // t^3 * P3

        return point;
    }

    private void OnDrawGizmos()
    {
        if (p0 == null || p1 == null || p2 == null || p3 == null)
            return;

        Gizmos.color = Color.cyan;
        Vector3 prevPos = p0;

        for (int i = 1; i <= 20; i++)
        {
            float step = i / 20f;
            Vector3 currentPos = CalculateBezierPoint(step, p0, p1, p2, p3);
            Gizmos.DrawLine(prevPos, currentPos);
            prevPos = currentPos;
        }

        // Draw tangent handles
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(p0, p1);
        Gizmos.DrawLine(p3, p2);
    }

    public void StartSwoop()
    {
        
        if(currentState == EnemyState.Formation)
        {
            t = 0f;
            if (type == EnemyType.Flagship)
            {
                gridManager.FindReinforcements(transform,this);
            }
            currentState = EnemyState.Diving;
            AudioManager.instance.PlaySFX(3);
        }
        
    }
    

    public void Death()
    {
        if (type == EnemyType.Blue)
        {
            if (currentState == EnemyState.Diving)
            {
                gridManager.AddScore(60);
            }
            else
            {
                gridManager.AddScore(30);             
            }
        }
        if (type == EnemyType.Purple)
        {
            if (currentState == EnemyState.Diving)
            {
                gridManager.AddScore(80);
            }
            else
            {
                gridManager.AddScore(40);
            }
        }
        if (type == EnemyType.Red)
        {
            if (currentState == EnemyState.Diving || currentState == EnemyState.Escorting)
            {
                gridManager.AddScore(100);
            }
            else
            {
                gridManager.AddScore(50);
            }
        }
        if (type == EnemyType.Flagship)
        {
            if (currentState == EnemyState.Diving)
            {
               if(numOfEscorts == 2)
                {
                    if(red1 == null && red2 == null)
                    {
                        gridManager.AddScore(800);
                    }
                    else
                    {
                        gridManager.AddScore(300);
                    }
                }
                if(numOfEscorts == 1)
                {
                    gridManager.AddScore(200);
                }
                if(numOfEscorts == 0)
                {
                    gridManager.AddScore(150);
                }
                numOfEscorts = 0;
            }
            else
            {
                gridManager.AddScore(60);
            }
        }

        anim.SetBool("isDead", true);
        currentState = EnemyState.Dead;
        AudioManager.instance.PlaySFX(2);


    }
}
