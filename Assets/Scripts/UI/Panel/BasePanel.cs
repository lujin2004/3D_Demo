using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BasePanel : MonoBehaviour
{
    public Dictionary<string ,List<UIBehaviour>>controlDic=new Dictionary<string, List<UIBehaviour>>();

    #region 可重写的生命周期函数
    protected virtual void Awake()
    {
        FindChildrenControl<Button>();
        FindChildrenControl<Image>();
        FindChildrenControl<Text>();
        FindChildrenControl<TextMeshPro>();
        FindChildrenControl<Toggle>();
        FindChildrenControl<Slider>();
        FindChildrenControl<ScrollRect>();
    }

    protected virtual void Start()
    {
    }
    protected virtual void OnEnable()
    {
    }
    protected virtual void OnDisable()
    {
    }
    protected virtual void OnDestroy()
    {
    }
    #endregion

    #region 供UIManager调用的绑定快捷键的方法
    public virtual void OnExit(InputAction.CallbackContext ctx) { }
    public virtual void OnC_Key(InputAction.CallbackContext ctx) { }
    public virtual void OnB_Key(InputAction.CallbackContext ctx) { }
    public virtual void OnEnter(InputAction.CallbackContext ctx) { }
    #endregion


    public virtual void Show()
    {
        this.gameObject.SetActive(true);
    }
    public virtual void Hide()
    { 
        this.gameObject.SetActive(false);
    }
    //获取子对象上所有控件
    private void FindChildrenControl<T>()where T : UIBehaviour
    {
        T[] controls=this.GetComponentsInChildren<T>();

        foreach(T c in controls)
        {
            if(controlDic.ContainsKey(c.gameObject.name))
                controlDic[c.gameObject.name].Add(c);
            else
                controlDic.Add(c.gameObject.name, new List<UIBehaviour>() { c} );
        }
    }

    //获取指定控件
    protected T GetControl<T>(string name) where T : UIBehaviour
    {
        if (controlDic.ContainsKey(name))
        {
            foreach(UIBehaviour c in controlDic[name])
            {
                if (c is T)
                {
                    return c as T;
                }
            }
        }
        return null;
    }


}
