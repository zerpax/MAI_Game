using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;


[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    public float speed;
    [HideInInspector]public Rigidbody _rb;

    [HideInInspector] public Vector3 lastVelocity; 
    
    [HideInInspector]public GameObject target;
    private UnityEvent<Collision, Bullet> _itemCollision;
    
    [HideInInspector] public bool destroyOnCollision = true;

    public int CurrentRicochets { get; set; } = 0;

    [HideInInspector] public bool spawner = true;
    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb.linearVelocity = transform.forward * speed;
        target = Player.instance.boss;
        foreach (BulletEffect effect in Player.instance.effects.GetActiveEffects())
        {
            effect.OnSpawn(this);
        }
        StartCoroutine(TimeOut());
        
        Player.instance.GameOver.AddListener(OnGameOver);
    }
    

    private void FixedUpdate()
    {
        foreach (BulletEffect effect in Player.instance.effects.GetActiveEffects())
        {
            effect.OnUpdate(this);
        }
        lastVelocity = _rb.linearVelocity;
    }

    private IEnumerator TimeOut()
    {
        yield return new WaitForSeconds(5f);
        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject != target)
        {
            foreach (BulletEffect effect in Player.instance.effects.GetActiveEffects())
            {
                effect.OnItemCollision(collision, this);
            }
        }

        if (destroyOnCollision)
        {
            Destroy(gameObject);
        }
    }
    
    private void OnGameOver()
    {
        Destroy(gameObject);
    }

}
