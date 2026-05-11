using System;
using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "PoisonEffect", menuName = "Scriptable Objects/PoisonEffect")]
public class PoisonEffect : BulletEffect
{
    private int dmg = 1;

    private void OnEnable()
    {
        displayName = "Posion";
        description = "Damage boss over time";
    }

    public override void OnBossCollision(Collision collision, Boss boss)
    {
        boss.StartCoroutine(PoisonDamage(boss));
    }

    private IEnumerator PoisonDamage(Boss boss)
    {
        for (int i = 0; i < 5; i++)
        {
            yield return new WaitForSecondsRealtime(1f);
            boss.Damaged.Invoke(dmg);
        }
    }
}