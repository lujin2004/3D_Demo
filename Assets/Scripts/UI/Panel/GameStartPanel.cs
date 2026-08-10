using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameStartPanel : BasePanel
{
    private Button btnStart;
    private Button btnExit;


    protected override void Awake()
    {
        base.Awake();
        btnStart = GetControl<Button>("btnStart");
        btnExit = GetControl<Button>("btnExit");
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        btnStart.onClick.RemoveListener(OnStart);
        btnExit.onClick.RemoveListener(OnExit);
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        btnStart.onClick.AddListener(OnStart);
        btnExit.onClick.AddListener(OnExit);
    }

    protected override void Start()
    {
        base.Start();
    }

    private void OnStart()
    {
        SceneMgr.GetInstance().LoadSenceAsyn("CityScene",()=>
        {
            UIManager.GetInstance().HidePanel("GameStartPanel");
            
        });
    }
    private void OnExit()
    {

    }
}
