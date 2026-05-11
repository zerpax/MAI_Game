using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "SplitEffect", menuName = "Scriptable Objects/Effects/Split")]
public class SplitEffect : BulletEffect
{
    [SerializeField] private float splitDelay = 1f;
    [SerializeField] private float splitAngle = 30f;

    public override void OnSpawn(Bullet bullet)
    {
        if (bullet.spawner)
        {
            bullet.StartCoroutine(SplitAfterDelay(bullet));
        }
    }

    private IEnumerator SplitAfterDelay(Bullet bullet)
    {
        yield return new WaitForSeconds(splitDelay);

        Rigidbody rb = bullet._rb;

        Vector3 velocity = rb.linearVelocity;
        float speed = velocity.magnitude;

        Quaternion leftRotation = Quaternion.Euler(0, -splitAngle, 0);
        Quaternion rightRotation = Quaternion.Euler(0, splitAngle, 0);
            
        SpawnBullet(bullet, leftRotation);
        SpawnBullet(bullet, rightRotation);
    }

    private void SpawnBullet(Bullet original, Quaternion rotation)
    {
        Bullet newBullet = Instantiate(
            original,
            original.transform.position,
            original.transform.rotation * rotation
        );
        newBullet.spawner = false;
    }
}