using UnityEngine;
using UnityEngine.InputSystem;

public class Gun : MonoBehaviour
{
    [HideInInspector]
    public GameObject _bullet;
    [SerializeField]
    private Transform _muzzle;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        Player.instance.Shooting.AddListener(Shoot);
    }

    // Update is called once per frame
    private void Update()
    {
        
    }

    public void Shoot(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            if (_bullet != null && _muzzle != null)
            {
                Instantiate(_bullet, _muzzle.position, transform.rotation);
            }
        }
    }
}
