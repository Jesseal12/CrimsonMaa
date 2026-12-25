using UnityEngine;

public class Firepuddle : MonoBehaviour
{
    [SerializeField] EnemyData enemyData;
    [SerializeField] float puddleLifeTime;
    private float timer;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            enemyData = other.GetComponent<EnemyData>();
            enemyData.GetBool(true);
            enemyData = null;

        }
        
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            enemyData = other.GetComponent<EnemyData>();
            enemyData.GetBool(false);
            enemyData = null;
        }

    }


    private void Update()
    {
        timer += Time.deltaTime;

        if (timer > puddleLifeTime) { 
         Destroy(gameObject);
        
        }
    }


}
