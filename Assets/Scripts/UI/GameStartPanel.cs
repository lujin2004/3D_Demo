using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameStartPanel : BasePanel
{
    // Start is called before the first frame update
    void Start()
    {
        
        GetControl<Button>("btnStart").onClick.AddListener(OnStartClick);
        GetControl<Button>("btnExit").onClick.AddListener(OnExitClick);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnStartClick()
    {
        Debug.Log("¿ªÊ¼");
    }
    public void OnExitClick()
    {
        Debug.Log("ÍË³ö");
    }
}
