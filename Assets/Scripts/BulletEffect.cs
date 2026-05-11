using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "BulletEffect", menuName = "Scriptable Objects/BulletEffect")]
public abstract class BulletEffect : ScriptableObject
{
    public string displayName;
    public string description;
    
    public virtual void OnSpawn(Bullet bullet)
    {
    }

    public virtual void OnBossCollision(Collision collision, Boss boss)
    {
    }

    public virtual void OnItemCollision(Collision collision, Bullet bullet)
    {
    }

    public virtual void OnUpdate(Bullet bullet)
    {
    }
}


