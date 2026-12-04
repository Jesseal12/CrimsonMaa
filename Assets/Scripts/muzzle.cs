using UnityEngine;

public class muzzle : MonoBehaviour
{
   [SerializeField] private PlayerControl playerControl;
    [SerializeField] private gun parentGun;

   

    private void OnEnable()
    {
       parentGun.GetTransform(gameObject.transform);
    }

    private void OnDisable()
    {
        parentGun.GetTransform(gameObject.transform);
    }
}
