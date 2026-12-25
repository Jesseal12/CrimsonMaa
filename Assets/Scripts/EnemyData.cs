using UnityEngine;
using UnityEngine.UIElements;

public class EnemyData : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   [SerializeField] private GameObject player;
   [SerializeField] private float movementSpeed=1f;

    [SerializeField] private float health;
    [SerializeField] private float damage;
    [SerializeField] private bool DoT_IS_Active;
    private float timer;
    [SerializeField] private float dotCooldown;
    [SerializeField] private float damageFromDoT;
    void Start()
    {
        player =GameObject.FindGameObjectWithTag("Player");
    }

    public void GetDamage(float dmg)
    {

        health -= dmg;

        if(health <= 0) { 
          Destroy(gameObject); 
        
        }

    }

    public void GetBool(bool dot)
    {

        DoT_IS_Active = dot;
    }

    public float DealDamage(float health)
    {

        health -= damage;
        return health;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (DoT_IS_Active) {

            if (timer > dotCooldown) { 
                GetDamage(damageFromDoT);
                timer = 0;

            }
            else
            {
                timer += Time.deltaTime;
            }
        
        
        }


        transform.LookAt(player.transform.position);
        var movement = movementSpeed*Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, player.transform.position, movement);
    }
}
