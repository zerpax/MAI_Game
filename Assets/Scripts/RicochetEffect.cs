using Unity.VisualScripting.FullSerializer;
using UnityEngine;

[CreateAssetMenu(fileName = "RicochetEffect", menuName = "Scriptable Objects/Effects/Ricochet")]
public class RicochetEffect : BulletEffect
{
    [SerializeField] private int maxRicochets = 3;
    [SerializeField] private float speedMultiplier = 1f;

    public override void OnItemCollision(Collision collision, Bullet bullet)
    {
        bullet.destroyOnCollision = false;
        if (bullet.CurrentRicochets >= maxRicochets)
        {
            Destroy(bullet);
            return ;
        }

        Rigidbody rb = bullet._rb;
        

        Vector3 incoming = bullet.lastVelocity.normalized;

        
        MonoBehaviour.print(incoming);
        Vector3 normal = collision.contacts[0].normal;

        Vector3 reflected = Vector3.Reflect(incoming, normal);



        rb.linearVelocity = reflected * bullet.speed * speedMultiplier;

        bullet.CurrentRicochets++;

    }
}