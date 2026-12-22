using System.Collections;
using UnityEngine;

public class gun : MonoBehaviour
{
    [SerializeField] private GameObject ammo;
    [SerializeField] private Transform muzzle;
    [SerializeField] private int id;
    [SerializeField] float projectileSpeed=5f;
    [SerializeField] private PlayerControl player;

    [SerializeField] private bool canSpawn = true;

    [SerializeField] private bool Released = false;

    [SerializeField] private GameObject bulletToShoot;

    [SerializeField] private Rigidbody rb;

    [SerializeField] private ammoScript ammoS;

    [SerializeField] private Transform bulletScale;
    private float timer = 0;
    private float cooldown_gun=0.5f;

    private void Awake()
    {
       
        player = FindAnyObjectByType<PlayerControl>();
    }


   
   
    public void SetBool(bool update)
    {
        Released = update;

    }


    
    public void GetTransform(Transform point)
    {
        if (muzzle == null)
        {
            muzzle = point;
        }
        else if (muzzle != null)
        {
            muzzle = point;
        }
        else
        {

            print("how did we get here");
        }
    }
    
    public void Shoot()
    {

        if (id == 1)
        {
            gunShootID1();
        }
        else if (id == 2)
        {

            // setting up a timer for cooldown. Coroutines do not work since all the function calls still happen 
            if (timer > cooldown_gun)
            {
                gunShootID2();
            }
            else
            {

                timer += Time.deltaTime;
            }


        }
        else if (id == 3) {

            if (timer > cooldown_gun)
            {
                gunShootID3();
            }
            else
            {

                timer += Time.deltaTime;
            }



        }
    }
    private void gunShootID1()
    {
        // we check if the bullet can spawn
        if (canSpawn)
        {
            bulletToShoot = Instantiate(ammo, muzzle.transform.position, Quaternion.identity);
            rb = bulletToShoot.GetComponent<Rigidbody>();
            bulletScale = bulletToShoot.transform;
            canSpawn = false;

        }

        // while played is holding mouse bullet gets scaled bigger as in the bullet is charging.
        bulletToShoot.transform.position = muzzle.transform.position;
        Vector3 scale = bulletScale.localScale;
        scale.x += Time.deltaTime;
        scale.y += Time.deltaTime;
        scale.z += Time.deltaTime;
        bulletScale.localScale = scale;
        // we check if the bullet has scaled enough or the button is released in which case the Released bool 
        // in this script gets set as true
        if (scale.x > 3f || Released == true)
        {
            bulletToShoot = null;
            canSpawn = true;
            Vector3 temp = muzzle.transform.forward * projectileSpeed;
            rb.AddForce(temp, ForceMode.Impulse);


        } 

    }

    private void gunShootID2()
    {
        

        bulletToShoot = Instantiate(ammo, muzzle.transform.position, Quaternion.identity);
        rb = bulletToShoot.GetComponent<Rigidbody>();
        Vector3 temp = muzzle.transform.forward * projectileSpeed;
        rb.AddForce(temp, ForceMode.Impulse);
        bulletToShoot = null;
        timer = 0;
    }


    private void gunShootID3() {
        bulletToShoot = Instantiate(ammo, muzzle.transform.position, Quaternion.identity);
        rb = bulletToShoot.GetComponent<Rigidbody>();
        ammoS = bulletToShoot.GetComponent<ammoScript>();
        ammoS.getID(id);
        Vector3 temp = muzzle.transform.forward * projectileSpeed;
        rb.AddForce(temp, ForceMode.Impulse);
        bulletToShoot = null;
        ammoS = null;
        timer = 0;


    }






}

/* so here is the deal. we need multiple guns with different ways to shoot.One way of approaching is maybe an interface
  for this project however I have decided to have different methods and based on the gun id a shoot method will be used
 */






