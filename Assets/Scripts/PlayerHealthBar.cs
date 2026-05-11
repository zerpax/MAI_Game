using System.Collections.Generic;
using UnityEngine;

public class PlayerHealthBar : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private GameObject heartTemplate;
    private List<GameObject> Hearts;

    private float heartOffset = 100;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Vector3 heartPosition = transform.position;
        Hearts = new List<GameObject>();
        for (int i = 0; i < player.HP; i++)
        {

            
            Hearts.Add(Instantiate(heartTemplate, heartPosition, transform.rotation, this.transform));
            heartPosition.x += heartOffset; 
        }
        player.Damaged.AddListener(OnDamaged);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDamaged()
    {
        Destroy(Hearts[Hearts.Count - 1]);
        Hearts.RemoveAt(Hearts.Count - 1);
        
    }
}
