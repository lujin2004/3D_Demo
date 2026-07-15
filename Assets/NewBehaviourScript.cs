using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    public BasePanel NewGameObject;
    // Start is called before the first frame update
    void Start()
    {
        UIManager.GetInstance().ShowPanel<GamePlayPanel>("GamePlayPanel",E_UI_Layer.Bot,null);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
