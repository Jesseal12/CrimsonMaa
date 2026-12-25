using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{


    public static GameManager GM;

    [SerializeField] private bool level1;
    [SerializeField] private bool level2;
    [SerializeField] private bool level3;

    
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













    [Serializable]
    class PlayerSave
    {
        [SerializeField] private bool level1;
        [SerializeField] private bool level2;
        [SerializeField] private bool level3;


    }




}


