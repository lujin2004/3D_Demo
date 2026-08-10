using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GamePlayPanel :BasePanel
{
    private Button btnCharacter;
    private Button btnBackpack;
    private Button btnSetting;

    protected override void Awake()
    {
        base.Awake();

        btnCharacter = GetControl<Button>("characterBtn");
        btnBackpack = GetControl<Button>("backpackBtn");
        btnSetting = GetControl<Button>("settingBtn");
    }
    protected override void OnEnable()
    {
        base.OnEnable();

        btnCharacter.onClick.AddListener(OnCharacter);
        btnBackpack.onClick.AddListener(OnBackpack);
        btnSetting.onClick.AddListener(OnSetting);

    }
    protected override void Start()
    {
        base.Start();
        
    }
    
    protected override void OnDisable()
    {
        base.OnDisable();

        btnCharacter.onClick.RemoveListener(OnCharacter);
        btnBackpack.onClick.RemoveListener(OnBackpack);
        btnSetting.onClick.RemoveListener(OnSetting);

    }

    public override void Show()
    {
        base.Show();
        GameManager.Instance.SetMouseLockState(true);
    }


    #region 快捷键和按钮监听事件方法
    public void OnSetting() {  UIManager.GetInstance().ShowPanel<SettingPanel>("SettingPanel", E_UI_Layer.System, null); }
    protected void OnCharacter() {  UIManager.GetInstance().ShowPanel<CharacterPanel>("CharacterPanel", E_UI_Layer.Mid, null); }
    protected void OnBackpack() { UIManager.GetInstance().ShowPanel<BackpackPanel>("Backpack/BackpackPanel", E_UI_Layer.Mid, null); }

    public override void OnB_Key() { btnBackpack.onClick.Invoke(); }
    public override void OnC_Key() { btnCharacter.onClick.Invoke(); }
    public override void OnEsc() { btnSetting.onClick.Invoke(); }

    #endregion
}
