using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody))]

public class Boss : MonoBehaviour
{
    private Rigidbody rb;
    private enum BossPhase
    {
        Phase1,
        Phase2,
    }

    private bool canMove = true;
    
    [SerializeField]private float speed;
    
    
    [SerializeField]private GameObject checkpointParent;
    private List<GameObject> checkpoints;
    
    private Vector3 destination;

    private Vector3 targetPosition;
    [SerializeField] private GameObject bullet;
    [SerializeField] private float bulletSpeed = 5f;
    private bool canShoot = false;

    public UnityEvent<float> Damaged;
    public UnityEvent<Collision, Boss> BulletCollision;
    
    public float HP = 50;
    public float maxHP = 50; 


    private BossPhase phase;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        HP = maxHP;
        checkpoints = new List<GameObject>();
        rb = GetComponent<Rigidbody>();
        foreach (Transform checkpoint in checkpointParent.GetComponentsInChildren<Transform>()) {
            checkpoints.Add(checkpoint.gameObject);
        }
        destination = rb.position;
        Damaged.AddListener(OnDamaged);
        phase =  BossPhase.Phase1;
        
        Player.instance.effects.newEffect.AddListener(SubscribeEffect);

        canShoot = true;
    }

    private void SubscribeEffect(BulletEffect effect)
    {
        BulletCollision.AddListener(effect.OnBossCollision);
    }

    private void FixedUpdate()
    {
        MoveBoss();
        Shoot();
    }
    // Update is called once per frame
    private void Update()
    {
        
    }

    private void MoveBoss()
    {
        switch (phase)
        {
            case BossPhase.Phase1:
                StayStill();
                break;
            case BossPhase.Phase2:
                MoveBetweenCheckpoints();
                break;
        }
    }

    private void StayStill()
    {
        rb.linearVelocity = Vector3.zero;
    }
    
    private void MoveBetweenCheckpoints()
    {
        if (canMove)
        {
            Vector3 direction = destination - rb.position;
            rb.linearVelocity = direction.normalized * speed;
            direction.y = 0;
            if (direction.sqrMagnitude < speed)
            {
                StartCoroutine(MovingTimeOut());
            }


        }
        else
        {
            rb.linearVelocity = Vector3.zero;
        }
    }

    private IEnumerator MovingTimeOut()
    {
        rb.linearVelocity = Vector3.zero;
        canMove = false;
        yield return new WaitForSeconds(1f);
        canMove = true;
        int randIndex = Random.Range(0, checkpoints.Count);
        destination = checkpoints[randIndex].transform.position;
    }

    private void Shoot()
    {
        switch (phase)
        {
            case BossPhase.Phase1:
                ShootInCircle();
                break;
            case BossPhase.Phase2:
                ShootAtPlayer();
                break;
        }

        if (canShoot)
        {
            StartCoroutine(ShootingTimeOut(0.7f));
        }
    }
    
    private IEnumerator ShootingTimeOut(float seconds)
    {
        canShoot = false;
        yield return new WaitForSecondsRealtime(seconds);
        canShoot = true;
    }

    private void ShootInCircle()
    {
        if (canShoot)
        {
            for (int i = 0; i < 8; i++)
            {
                Instantiate(bullet, transform.position, transform.rotation * Quaternion.AngleAxis(45 * i, Vector3.up));
            }
            transform.rotation *= Quaternion.AngleAxis(15, Vector3.up);
        }

        
    }

    private void ShootAtPlayer()
    {
        if (canShoot)
        {
            targetPosition = Player.instance.transform.position;

            transform.LookAt(targetPosition);
            Instantiate(bullet, transform.position, transform.rotation);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.CompareTag("PlayerDamager"))
        {
            BulletCollision.Invoke(collision, this);
            Damaged.Invoke(2);
        }
    }
    
    private void OnDamaged(float dmg)
    {
        HP -= dmg;
        
        if (HP <= 0)
        {
            print(Player.instance.gameCount);
            Player.instance.gameCount++;
            if (Player.instance.gameCount >= 2)
            {
                Player.instance.Victory.Invoke();
            }
            else
            {
                Player.instance.GameOver.Invoke();
            }
            
        }
        else if (HP < maxHP * 0.6)
        {
            phase = BossPhase.Phase2;
        }

    }
    
}
