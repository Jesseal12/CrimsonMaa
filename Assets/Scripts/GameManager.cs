using UnityEngine;

public class GameManager : MonoBehaviour
{


    public static GameManager GM;



    
    private void Awake()
    {
        if (GM == null)
        {

            DontDestroyOnLoad(gameObject);
            GM = this;
        }
        else
        {
            Destroy(gameObject);

        }
    }
}
// Update is called once per frame


