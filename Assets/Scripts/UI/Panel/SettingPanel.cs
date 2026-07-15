using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SettingPanel : BasePanel
{
    private Transform audioPanel;
    private Transform otherPanel;
    private Transform currentPanel;

    private Toggle audioToggle;
    private Toggle otherToggle;
    private Button exitBtn;

    protected override void Awake()
    {
        base.Awake();

        audioPanel = transform.Find("audioPanel");
        otherPanel = transform.Find("otherPanel");

        audioToggle = GetControl<Toggle>("audioToggle");
        otherToggle = GetControl<Toggle>("otherToggle");
        exitBtn = GetControl<Button>("exitBtn");

        currentPanel = audioPanel;
    }
    protected override void OnEnable()
    {
        base.OnEnable();

        audioToggle.onValueChanged.AddListener(OnAudio);
        otherToggle.onValueChanged.AddListener(OnOther);
        exitBtn.onClick.AddListener(OnExit);
    }
    protected override void Start()
    {
        base.Start();

    }
    protected override void OnDisable()
    {
        base.OnDisable();

        audioToggle.onValueChanged.RemoveListener(OnAudio);
        otherToggle.onValueChanged.RemoveListener(OnOther);
        exitBtn.onClick.RemoveListener(OnExit);
    }

    
    private void OnAudio(bool isOn)
    {
        audioPanel.gameObject.SetActive(isOn);
    }
    private void OnOther(bool isOn)
    {
        otherPanel.gameObject.SetActive(isOn);
    }
    private void OnExit()
    {
        UIManager.GetInstance().HidePanel("SettingPanel");
    }

    public override void OnExit(InputAction.CallbackContext ctx)
    {
        exitBtn.onClick.Invoke();
    }
}
