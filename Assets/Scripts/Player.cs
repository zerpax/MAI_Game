using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody))]
public class Player : MonoBehaviour
{
    private Rigidbody _rb;
    Camera _camera;
    private Vector3 PlayerCameraOffset = new Vector3(0f, 11f, -8f);
    
    private Vector3 _direction = Vector3.zero;
    [SerializeField][Range(0, 100)]private float speed = 5;

    [SerializeField] private Weapon weapon;
    [SerializeField] private Transform weaponMount;

    [HideInInspector] public UnityEvent<InputAction.CallbackContext> Shooting;
    [HideInInspector] public UnityEvent Damaged;

    [HideInInspector]public int HP = 5;
    
    public static Player instance;

    public EffectsDatabase effects;

    public Boss bossPrefab;
    public GameObject boss;
    

    [HideInInspector] private bool canShoot = false;


    public UnityEvent GameOver;
    public int gameCount = 0;
    public UnityEvent Victory;
    
    
    private void Awake()
    {
        GameOver.AddListener(OnGameOver);
        _rb = GetComponent<Rigidbody>();
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        DontDestroyOnLoad(effects);
        Damaged.AddListener(OnDamaged);

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _camera = Camera.main;
        var gun = Instantiate(weapon.Gun, weaponMount.position, Quaternion.identity, gameObject.transform);
        gun.GetComponent<Gun>()._bullet = weapon.Bullet;
    }

    private void FixedUpdate()
    {
        MovePlayer();
        RotatePlayer();
    }

    // Update is called once per frame
    private void Update()
    {
        MoveCamera();
    }

    private void RotatePlayer()
    {
        Ray mouseRay = _camera.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, transform.position);
        float rayLength;
        if (groundPlane.Raycast(mouseRay, out rayLength))
        {
            Vector3 hitPoint = mouseRay.GetPoint(rayLength);
            transform.LookAt(hitPoint);
        }
    }

    public void OnMove(InputAction.CallbackContext ctx)
    {
        _direction = ctx.ReadValue<Vector2>();
    }
    
    private void MovePlayer()
    {
        var forward = Vector3.forward;
        var right = Vector3.right;
        
        forward.y = 0;
        right.y = 0;

        var velocity = (_direction.x * right + _direction.y * forward) * speed;
        
        _rb.linearVelocity = new Vector3(velocity.x, _rb.linearVelocity.y, velocity.z);
    }

    private void MoveCamera()
    {
        _camera.transform.position = _rb.position + PlayerCameraOffset;
    }

    public void OnShoot(InputAction.CallbackContext ctx)
    {
        Shooting.Invoke(ctx);
        if (canShoot)
        {
            StartCoroutine(ShootingTimeOut(0.5f));
        }
    }
    
    private IEnumerator ShootingTimeOut(float seconds)
    {
        canShoot = false;
        yield return new WaitForSecondsRealtime(seconds);
        canShoot = true;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Damager"))
        {
            Damaged.Invoke();
        }
    }

    private void OnDamaged()
    {
        HP -= 1;
        if (HP <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnGameOver()
    {
        transform.position = new Vector3(-1f, 1.5f, -15f);
        _camera.transform.position = transform.position +  PlayerCameraOffset;
        Destroy(boss);
        boss = Instantiate(bossPrefab, new Vector3(0,2,0), Quaternion.identity).gameObject;
        
    }
}
