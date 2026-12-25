using UnityEngine;

public class MortarAmmo : MonoBehaviour
{
    private float bulletDmg;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float maxHeight;
    [SerializeField] private GameObject FirePuddle;
    public void getDMG(float dmg)
    {
        bulletDmg = dmg;

    }


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Enemy"))
        {
            Instantiate(FirePuddle, gameObject.transform.position, Quaternion.identity);
            Destroy(gameObject);

        }

    
    }

    /* 
     for mortar we do not need lifetime since the idea is it gets destroyed when it collides with something
     so
     
     
     
     
     */
    private void Update()
    {
        if (transform.position.y > maxHeight)
        {
            rb.useGravity=true;
        }
    }

}
