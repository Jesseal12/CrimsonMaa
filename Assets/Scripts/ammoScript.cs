using Unity.VisualScripting;
using UnityEngine;

public class ammoScript : MonoBehaviour
{
    private int gunId;
    private float bulletDmg;
    [SerializeField] private float maxHeight;
    [SerializeField] private float lifeTime = 8f;
    [SerializeField] Rigidbody rb;
    
    public void getDMG(float dmg)
    {
        bulletDmg = dmg;

    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {

            Destroy(other.gameObject);
        }
    }

   
    /* in total there will be 3 ammo types. 1 basic ammo type ,1 ammo for 3rd gun and 1 special ammo
    if special ammo gets implemented then more different interactions with every gun will needed
     we need to transfer damage from gun to ammo and then eventually deliver it to the enemy 
    the idea is that ammmo script determins behaviour and gun only has to deal with shooting the ammo
    */
    private void Update()
    {
       
        
            lifeTime -= Time.deltaTime;
        
       
        if (lifeTime < 0)
        {
            Destroy(gameObject);
        }


       



    }


}
