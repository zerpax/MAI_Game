using UnityEngine;
using UnityEngine.UI;

public class BossHealthBar : MonoBehaviour
{
    [SerializeField] private GameObject boss;
    private Slider _slider;

    private void Awake()
    {
        _slider = GetComponent<Slider>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player.instance.GameOver.AddListener(Reset);
        Reset();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDamaged(float dmg)
    {
        _slider.value -= dmg;
    }

    private void Reset()
    {
        boss = Player.instance.boss; 
        Boss bossScript = boss.GetComponent<Boss>();
        bossScript.Damaged.AddListener(OnDamaged);
        _slider.maxValue = bossScript.maxHP;
        _slider.value = bossScript.maxHP;
    }
}
