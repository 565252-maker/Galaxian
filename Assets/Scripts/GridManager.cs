using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    Rigidbody2D rb;

    public EnemyScript bluePrefab;
    public EnemyScript redPrefab;
    public EnemyScript purplePrefab;
    public EnemyScript flagshipPrefab;

    ProjectileScript currentProjectile;
    EnemyScript minObj;
    public PlayerScript player;
    public UIScript uI;

    public List <EnemyScript> activeEnemies= new List<EnemyScript>();
    public List <EnemyScript> activeRed = new List<EnemyScript>(); 

    float speed = 0.3f;
    public float horizontalSpacing;
    public float verticalSpacing;
    float dodgeTimer;
    float diveT;
    float diveCooldown;
    int direction;
    int aliveFlags;
    float difficulty;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        diveCooldown = 5;
        direction = 1;
        rb = GetComponent<Rigidbody2D>();
        

        SpawnFormation();
        AudioManager.instance.PlayMusic(2);
        difficulty = 0;
    }

    // Update is called once per frame
    void Update()
    {
        diveT += Time.deltaTime;

        if(diveT > diveCooldown && activeEnemies.Count >= 1 && player.currentState == PlayerScript.PlayerState.Alive)
        {
            while (true)
            {
                diveT = 0;
                int choice = Random.Range(0, activeEnemies.Count);
                if (activeEnemies[choice].type == EnemyScript.EnemyType.Red )
                {
                    aliveFlags = 0;
                    for(int i = 0; i < activeEnemies.Count; i++)
                    {
                        if (activeEnemies[i].type == EnemyScript.EnemyType.Flagship)
                        {
                            aliveFlags++;
                        }
                    }
                    if(aliveFlags == 0)
                    {
                        activeEnemies[choice].StartSwoop();
                        break;
                    }
                }
                else
                {
                    activeEnemies[choice].StartSwoop();
                    break;
                }
                   
            }
            
        }

        if(diveCooldown <= 0.3f)
        {
            diveCooldown = 0.3f;
        }

        if(activeEnemies.Count == 0)
        {
            SpawnFormation();
            difficulty += 0.2f;
            diveCooldown = 5 - difficulty;
            AudioManager.instance.PlayMusic(2);
        }

        if(currentProjectile == null)
        {
            GameObject proj = GameObject.FindGameObjectWithTag("Projectile");
            if(proj != null)
            {
                currentProjectile = proj.GetComponent<ProjectileScript>();
            }
           
        }
        

        dodgeTimer += Time.deltaTime;
        if(transform.position.x > 0.4f)
        {
            direction = -1;
        }
        if(transform.position.x < -0.4f)
        {
            direction = 1;
        }

        if(speed == 0 && dodgeTimer > 0.2f)
        {
            speed = 0.3f;
            currentProjectile.dodge = false;
        }

        if(currentProjectile != null && currentProjectile.dodge == true)
        {           
            DodgeBullet();
        }

        rb.linearVelocityX = speed * direction;
    }

    public void SpawnFormation()
    {
        SpawnRow(flagshipPrefab, 2, 0, horizontalSpacing);

        SpawnRow(redPrefab, 6, 1, horizontalSpacing);

        SpawnRow(purplePrefab, 8, 2, horizontalSpacing);

        for (int row = 3; row <6; row++)
        {
            SpawnRow(bluePrefab,10,row, horizontalSpacing);
        }
    }

    private void SpawnRow(EnemyScript prefab, int count, int rowIndex, float customXSpacing)
    {
        float rowStartX = -((count - 1) * customXSpacing) / 2;
        float yOffset = -rowIndex * verticalSpacing;

        for(int i = 0; i < count; i++)
        {
          
            Vector2 slotOffset = new Vector2(rowStartX + (i * customXSpacing), yOffset);

           
            Vector2 spawnPos = (Vector2)transform.position + slotOffset;

           
            EnemyScript enemy = Instantiate(prefab, spawnPos, Quaternion.identity);

            enemy.gridRoot = this.transform;
            enemy.formationSlotOffset = slotOffset;

            activeEnemies.Add(enemy);
        }
    }

    public void RemoveEnemy(EnemyScript enemy)
    {
        activeEnemies.Remove(enemy);
        if(enemy.type == EnemyScript.EnemyType.Red)
        {
            activeRed.Remove(enemy);
        }
        
        diveCooldown -= 0.1f;
        
    }

    public void DodgeBullet()
    {
        speed = 0;
        dodgeTimer = 0;
        
    }

    public void FindReinforcements(Transform pos,EnemyScript obj)
    {
        activeRed.Clear();
        EnemyScript minObj1 = null;
        EnemyScript minObj2 = null;
        for (int i = 0; i< activeEnemies.Count; i++)
        {
            if(activeEnemies[i].type == EnemyScript.EnemyType.Red)
            {
                activeRed.Add(activeEnemies[i]);
            }
        }

        if (activeRed.Count >= 1)
        {
            int iteration = 0;
            while (true)
            {
                float _minValue = 0;

                if(activeRed.Count >= 1)
                {
                    for (int i = 0; i < activeRed.Count; i++)
                    {
                        if (activeRed[i] != null)
                        {
                            activeRed[i].distanceFromFlag = Vector2.Distance(activeRed[i].transform.position, pos.position);
                            

                            if (activeRed[i].distanceFromFlag < _minValue || i == 0)
                            {
                                _minValue = activeRed[i].distanceFromFlag;
                                minObj = activeRed[i];

                            }
                        }

                    }
                }
                




                if (minObj1 == null && activeRed.Count >= 1)
                {
                    minObj1 = minObj;
                    activeRed.Remove(minObj);
                }
                if (minObj2 == null && activeRed.Count >= 1 && iteration == 1)
                {
                    minObj2 = minObj;
                    activeRed.Remove(minObj);
                }
                if (minObj1 != null)
                {
                    if (minObj2 != null)
                    {
                        break;
                    }

                }
                if( activeRed.Count <= 0)
                {
                    break;
                }
                iteration++;

            }

            minObj1.currentState = EnemyScript.EnemyState.Escorting;
            minObj1.escortOffset = new Vector2(-0.6f, -0.3f);
            minObj1.flagship = obj;
            obj.numOfEscorts = 1;
            obj.red1 = minObj1;

            if(minObj2 != null)
            {
                minObj2.currentState = EnemyScript.EnemyState.Escorting;
                minObj2.escortOffset = new Vector2(0, -0.3f);
                minObj2.flagship = obj;
                obj.numOfEscorts = 2;
                obj.red2 = minObj2;
            }
            

            minObj1 = null;
            minObj2 = null;
        }
    }

    public void AddScore(int score)
    {
        uI.score += score;
        uI.oneUpScore += score;
    }
}
