using UnityEngine;
using UnityEngine.Events;

public class ModMenu : MonoBehaviour
{
    public EffectsDatabase effects;
    public UnityEvent MenuActive;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player.instance.GameOver.AddListener(OnRespawn);
        OnRespawn();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnRespawn()
    {
        gameObject.SetActive(true);
        Time.timeScale = 0;
        MenuActive.Invoke();
    }

    public void OnChoice(BulletEffect effect)
    {
        if (effect != null)
        {
            effects.ActivateEffect(effect);
        }
        Time.timeScale = 1;
        gameObject.SetActive(false);
    }
    
}
