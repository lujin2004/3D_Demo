using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{   
    public static GameManager Instance {  get; private set; }
    public void Awake()
    {
        DontDestroyOnLoad(gameObject);
        Instance = this;
    }

    void Start()
    {
        UIManager.GetInstance().ShowPanel<GameStartPanel>("GameStartPanel", E_UI_Layer.Top, null);
    }


    void Update()
    {
        
    }
}
