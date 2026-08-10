using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CitySceneMgr : MonoBehaviour
{
    private void Awake()
    {
        EnterScene();
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void EnterScene()
    {
        UIManager.GetInstance().ShowPanel<GamePlayPanel>("GamePlayPanel", E_UI_Layer.Bot, null);
        //UIManager.GetInstance().ShowPanel<BattlePlayPanel>("Battle/BattlePlayPanel", E_UI_Layer.Bot, null);
        ResMgr.GetInstance().Load<GameObject>("Perfab/Player");
    }
}
