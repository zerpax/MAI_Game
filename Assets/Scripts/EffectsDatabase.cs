using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "EffectsDatabase", menuName = "Scriptable Objects/EffectsDatabase")]
public class EffectsDatabase : ScriptableObject
{
    [SerializeField] private  List<BulletEffect> effects;
    private List<BulletEffect> _activeEffects;
    private List<BulletEffect> _remainingEffects;
    
    public UnityEvent<BulletEffect> newEffect;

    private void OnEnable()
    {
        _activeEffects = new List<BulletEffect>();
        _remainingEffects = new List<BulletEffect>(effects);
    }
    
    public BulletEffect PullRandomEffect()
    {
        if (_remainingEffects.Count > 0)
        {
            int index = Random.Range(0, _remainingEffects.Count);

            BulletEffect effect = _remainingEffects[index];

            _remainingEffects.Remove(effect);

            return effect;
        }

        return null;
    }

    public void ReturnEffectInPool(BulletEffect effect)
    {
        _remainingEffects.Add(effect);
    }

    public BulletEffect ActivateEffect(BulletEffect effect)
    {
        _remainingEffects.Remove(effect);
        _activeEffects.Add(effect);
        newEffect.Invoke(effect);
        return effect;
    }

    public List<BulletEffect> GetActiveEffects()
    {
        return _activeEffects;
    }


    public List<BulletEffect> GetRemainingEffects()
    {
        return _remainingEffects;
    }
}
