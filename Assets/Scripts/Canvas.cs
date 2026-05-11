using UnityEngine;

public class Canvas : MonoBehaviour
{
    [SerializeField] private GameObject victoryScreen;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player.instance.Victory.AddListener(OnVictory);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void OnVictory()
    {
        print("Victory");
        victoryScreen.SetActive(true);
        
        Time.timeScale = 0;
    }
}
