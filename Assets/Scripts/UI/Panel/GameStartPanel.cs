using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameStartPanel : BasePanel
{
    private Button btnStart;
    private Button btnExit;

    #region
    public override void OnB_Key(InputAction.CallbackContext ctx)
    {
        base.OnB_Key(ctx);
    }

    public override void OnC_Key(InputAction.CallbackContext ctx)
    {
        base.OnC_Key(ctx);
    }

    public override void OnEnter(InputAction.CallbackContext ctx)
    {
        base.OnEnter(ctx);
    }

    public override void OnExit(InputAction.CallbackContext ctx)
    {
        base.OnExit(ctx);
    }
    #endregion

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
            UIManager.GetInstance().ShowPanel<GamePlayPanel>("GamePlayPanel", E_UI_Layer.Bot, null);
        });
    }
    private void OnExit()
    {

    }
}
