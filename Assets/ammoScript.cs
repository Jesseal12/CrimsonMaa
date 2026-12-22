using Unity.VisualScripting;
using UnityEngine;

public class ammoScript : MonoBehaviour
{
    private int gunId;
    private float dmg;
    [SerializeField] private float maxHeight;
    [SerializeField] private float lifeTime = 8f;
    [SerializeField] Rigidbody rb;
    public void getID(int id)
    {
        gunId = id;


    }
    public void getDMG(int dmg)
    {


    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {

            Destroy(other.gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            
            
            Destroy(collision.gameObject);
            Destroy(gameObject);

        }
    }
    // in total there will be 3 ammo types. 1 basic ammo type ,1 ammo for 3rd gun and 1 special ammo
    // if special ammo gets implemented then more different interactions with every gun will needed
    // we need to transfer damage from gun to ammo and then eventually deliver it to the enemy 
    private void Update()
    {
        if (gunId != 3)
        {
            lifeTime -= Time.deltaTime;
        }
       
        if (lifeTime < 0)
        {
            Destroy(gameObject);
        }


        if(gameObject.transform.position.y > maxHeight)
        {

            rb.useGravity=true;
        }



    }


}
