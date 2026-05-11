using System.Collections;
using UnityEngine;


[RequireComponent(typeof(Rigidbody))]

public class EnemyBullet : MonoBehaviour
{
    
    [SerializeField] private float bulletSpeed = 5f;
    private Rigidbody _rb;
    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb.linearVelocity = transform.forward.normalized * bulletSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private IEnumerator TimeOut()
    {
        yield return new WaitForSeconds(5f);
        Destroy(gameObject);
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}
