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

        DataManager.GetInstance().Init();
        
    }

    void Start()
    { 
        UIManager.GetInstance().ShowPanel<GameStartPanel>("GameStartPanel", E_UI_Layer.Top, null);
    }


    void Update()
    {
        
    }

    public void SetMouseLockState(bool lockState)
    {
        if (lockState)
        {
            Cursor.lockState = CursorLockMode.Locked;   // 锁定到屏幕中心
            Cursor.visible = false;                      // 隐藏鼠标
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;      // 解锁
            Cursor.visible = true;                       // 显示鼠标
        }
    }
}
