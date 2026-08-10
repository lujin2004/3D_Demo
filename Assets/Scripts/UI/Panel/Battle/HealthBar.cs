using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Player character;
    public Image bar;

    private void OnDamage(float currentHealth,int maxHealth)
    {
        bar.fillAmount=currentHealth/maxHealth;
    }
    // Start is called before the first frame update
    void Start()
    {
        character = GameObject.Find("Player(Clone)").GetComponent<Player>();
        EventCenter.AddListener(Events.playerHitted,OnDamage);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
