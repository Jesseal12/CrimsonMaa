using UnityEngine;

public class gun : MonoBehaviour
{
    [SerializeField] private GameObject ammo;
    [SerializeField] private Transform muzzle;
    [SerializeField] private int id=1;
    [SerializeField] float projectileSpeed=5f;
    [SerializeField] private PlayerControl player;
    [SerializeField] private bool canSpawn = true;
    [SerializeField] private bool Released = false;
    [SerializeField] private GameObject bulletToShoot;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform bulletScale;

    private void Awake()
    {
       
        player = FindAnyObjectByType<PlayerControl>();
    }


    public int gunId()
    {
        

        return id;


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
    }
  private  void gunShootID1()
    {
        if (canSpawn)
        {
            bulletToShoot = Instantiate(ammo, muzzle.transform.position, Quaternion.identity);
            rb = bulletToShoot.GetComponent<Rigidbody>();
            bulletScale = bulletToShoot.transform;
            canSpawn = false;

        }
        bulletToShoot.transform.position = muzzle.transform.position;
        Vector3 scale = bulletScale.localScale;
        scale.x += Time.deltaTime;
        scale.y += Time.deltaTime;
        scale.z += Time.deltaTime;
        bulletScale.localScale = scale;
        if (scale.x > 3f || Released== true)
        {
            bulletToShoot = null;
            canSpawn = true;
            Vector3 temp = muzzle.transform.forward * projectileSpeed;
            rb.AddForce(temp, ForceMode.Impulse);


        }



    }








}

/* so here is the deal. we need multiple guns with different ways to shoot.One way of approaching is maybe an interface
  for this project however I have decided to have different methods and based on the gun id a shoot method will be used
 when thinking about the way this is built perhaps interfaces for gun could have been a better idea oh well....
 */
 





