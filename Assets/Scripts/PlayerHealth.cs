using UnityEngine;
using UnityEngine.UI;
public class PlayerHealth : MonoBehaviour
{

    public float health;
    public float maxHealth;
    public Image healthBar;
    public Vector2 originalPosition;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maxHealth = health;
        originalPosition = GameObject.FindGameObjectWithTag("Player").transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        healthBar.fillAmount = Mathf.Clamp(health / maxHealth, 0.0f, 1.0f);
        
        if (health <= 0.0f)
        {
            GameObject.FindGameObjectWithTag("Player").transform.position = originalPosition;
            health = maxHealth;
        }
        
    }
}