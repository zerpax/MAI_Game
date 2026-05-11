using UnityEngine;

[CreateAssetMenu(
    fileName = "HomingEffect",
    menuName = "Scriptable Objects/Effects/Homing Effect")]
public class HomingEffect : BulletEffect
{
    [SerializeField] private float angularSpeed = 5f; 

    public override void OnUpdate(Bullet bullet)
    {
        Rigidbody rb = bullet._rb;

        Vector3 velocity = rb.linearVelocity;

        if (velocity.sqrMagnitude < 0.001f)
            return;

        Vector3 currentDir = velocity.normalized;
        Vector3 toTarget = (bullet.target.transform.position - bullet.transform.position).normalized;

        Vector3 rotationAxis = Vector3.Cross(currentDir, toTarget);

        float turnDirection = Mathf.Sign(rotationAxis.y); 

        float angleStep = angularSpeed * Time.fixedDeltaTime;

        Quaternion rotation = Quaternion.AngleAxis(turnDirection * angleStep, Vector3.up);

        Vector3 newDir = rotation * currentDir;

        rb.linearVelocity = newDir * velocity.magnitude;
    }
}