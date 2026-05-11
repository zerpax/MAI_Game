using TMPro;
using UnityEngine;

public class ModMenuItem : MonoBehaviour
{
    [SerializeField]private ModMenu modMenu;
    [SerializeField]private TMP_Text displayName;
    [SerializeField]private TMP_Text description;

    private BulletEffect effect;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        modMenu.MenuActive.AddListener(RollEffets);
    }
    

    private void RollEffets()
    {
        print(modMenu.effects.GetRemainingEffects().Count);
        effect = modMenu.effects.PullRandomEffect();
        if (effect != null)
        {
            displayName.text = effect.displayName;
            description.text = effect.description;
        }
        else
        {
            displayName.text = "";
            description.text = "";
        }
    }
    
    public void OnClick()
    {
        modMenu.OnChoice(effect);
    }
}
