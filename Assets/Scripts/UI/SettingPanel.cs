using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SettingPanel : BasePanel
{
    public Transform audioPanel;
    public Transform otherPanel;

    private Toggle audioToggle;
    private Toggle otherToggle;
    private Button exitBtn;

    // Start is called before the first frame update
     void Start()
    {
        Init();

        audioPanel = transform.Find("audioPanel");
        otherPanel = transform.Find("otherPanel");

        audioToggle = GetControl<Toggle>("audioToggle");
        otherToggle = GetControl<Toggle>("otherToggle");
        exitBtn=GetControl<Button>("exitBtn");

        audioToggle.onValueChanged.AddListener((ctx)=>audioPanel.gameObject.SetActive(ctx));
        otherToggle.onValueChanged.AddListener((ctx) => otherPanel.gameObject.SetActive(ctx));
        exitBtn.onClick.AddListener(Hide);
    }

    

    // Update is called once per frame
    void Update()
    {
        
    }

    protected override void Init()
    {
        base.Init();
    }
    protected override void OnExit(InputAction.CallbackContext ctx)
    {
        base.OnExit(ctx);
        exitBtn.onClick.Invoke();
    }
}
