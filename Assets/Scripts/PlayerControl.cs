using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms;
using UnityEngine.UI;
public class PlayerControl : MonoBehaviour
{
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference attackAction;
    [SerializeField] private InputActionReference pauseAction;
    [SerializeField] private InputActionReference gunSwap;
   // [SerializeField] private PlayerControlSettingsSo settingsSo;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float rotatePlayer;
    private Vector2 movement;
    private bool attack;
    private Ray ray;
    [SerializeField] private GameObject mousePos;

    [SerializeField] private Canvas pauseMenu;
    [SerializeField] private gun[] gunScripts;
    [SerializeField] private gun currentGun;

    [SerializeField ]private int PauseValue =1;
    
    [SerializeField] float projectileSpeed;
    
    
    [SerializeField] private LayerMask mask;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Camera Camera;


    



    private void Awake()
    {
        
       

        gunScripts[0].gameObject.SetActive(true);
        currentGun = gunScripts[0];
      //  currentMuzzle = gunScripts[0].GetComponentInChildren<Transform>();
        /* I tried using getcomponentinchildren what i noticed that the engine keeps using parent transform.
           current theory is getcomponentinchildren sets values directly to the parent. So I need a function that sets transform
        */
        Camera =FindAnyObjectByType<Camera>();
        rb = GetComponent<Rigidbody>();
        moveAction.action.Enable();
        attackAction.action.Enable();
        pauseAction.action.Enable();
        gunSwap.action.Enable();
        
    }

    

    public void SwitchGun()
    { // we check which current gun is active on the scene and set it as the active gun script
        if (gunScripts[0].gameObject.activeSelf)
        {
            gunScripts[0].gameObject.SetActive(false);
            gunScripts[1].gameObject.SetActive(true);
            currentGun = gunScripts[1];
        }
        else if (gunScripts[1].gameObject.activeSelf)
        {
            gunScripts[1].gameObject.SetActive(false);
            gunScripts[2].gameObject.SetActive(true);
            currentGun = gunScripts[2];

        }
        else if (gunScripts[2].gameObject.activeSelf) {

            gunScripts[2].gameObject.SetActive(false);
            gunScripts[0].gameObject.SetActive(true);
            currentGun = gunScripts[0];
        
        
        }
           /* from code quality standpoint this is repetitive and with even more guns it does get messy.
             For that reason limiting the amount of guns per level or different implementation is needed
            */
        
    }


    // Update is called once per frame
    void Update()
    {
       movement = moveAction.action.ReadValue<Vector2>();
       attack = attackAction.action.IsPressed();
       ray = Camera.ScreenPointToRay(Mouse.current.position.ReadValue());
        LayerMask mask = LayerMask.GetMask("Ground");
        RaycastHit hit;
        if(Physics.Raycast(ray, out hit,Mathf.Infinity,mask))
        {
            Vector3 position=hit.point;
           Vector3 positionCorrection = new Vector3(position.x,position.y+0.3f,position.z);
            mousePos.transform.position = positionCorrection;
            
        }

        // setting timescale trough pause button. we want it to check if bigger than 0 for different possible use cases
        if (pauseAction.action.triggered == true)
        {
            PauseValue = PauseValue * -1;
            if (PauseValue < 0)
            {
                Debug.Log("pausing time");
                Time.timeScale = 0;
                pauseMenu.gameObject.SetActive(true);

            }
            else if (PauseValue > 0)
            {
                pauseMenu.gameObject.SetActive(false);
                Debug.Log("Time resumes");
                Time.timeScale = 1;


            }

        }
        if (gunSwap.action.triggered == true) {

            SwitchGun();
        
        }


    }

    
    public void FixedUpdate()
    {
        if (attack)
        {
           
          currentGun.Shoot();
          // shoot here!
        }

        if (attackAction.action.WasReleasedThisFrame() == true)
        {
            // we have to release the bullet being shot. 
            currentGun.SetBool(true);
            currentGun.Shoot();

        }
        else
        {
           currentGun.SetBool(false);


        }
       
        Vector3 dir = new(movement.x,0f, movement.y);
        Vector3 velocity = dir * 5f;


        // Vector3 lookDir = new(rotation.x, 0f, rotation.y);
        //Vector3 lookVelocity = lookDir * 0.5f;

        // we set rotation and trough slerp determine the speed at which the player rotates. 0 stops player;
        /* X axis aligned with cross product between forward and upwards. z is aligned with forward and 
         y axis is a cross cross product of x axis and z axis. For this to currently work we can't have the player look up 
        or down. The player objects breaks and will look even with restrictions. Quaternion seems to ignore restrictions.
        so one fix is a rotation function that rotates only horrizontaly or making sure the ball is 
        always on the same level as player.
        for this project I plan to to just have the ball position adjusted so that the player can not turn up or down
        
        */
        var rotation = Quaternion.LookRotation(mousePos.transform.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation,
           rotation, Time.deltaTime * rotatePlayer);
       
        rb.linearVelocity= new Vector3(velocity.x,0, velocity.z);
     


    }

    // objecti jolla on t‰‰ script tuhoutuu niin
    private void OnDestroy()
    {
        
    }

    private void OnDisable()
    {
        // kun halutaan avata xp ui menu disablataan object
        moveAction.action.Disable();
        attackAction.action.Disable();
        pauseAction.action.Disable();
        gunSwap.action.Disable();
    }
}
