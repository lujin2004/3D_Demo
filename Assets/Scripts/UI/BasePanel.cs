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

    void Awake()
    {
        FindChildrenControl<Button>();
        FindChildrenControl<Image>();
        FindChildrenControl<Text>();
        FindChildrenControl<TextMeshPro>();
        FindChildrenControl<Toggle>();
        FindChildrenControl<Slider>();
        FindChildrenControl<ScrollRect>();
    }

    void Start()
    {
        Init();
    }

    #region 子类中可调用的初始化方法
    protected virtual void Init()
    {
        //添加快捷键监听
        InputManager.instance.inputActions.UI.Exit.performed += OnExit;
        InputManager.instance.inputActions.UI.Character.performed += OnCharacter;
        InputManager.instance.inputActions.UI.BackPack.performed += OnBackPack;
    }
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
                if(c is T)
                    return c as T;
            }
        }
        return null;
    }

    #region 玩家输入监听事件虚方法
    protected virtual void OnExit(InputAction.CallbackContext ctx) { }
    protected virtual void OnCharacter(InputAction.CallbackContext ctx) { }
    protected virtual void OnBackPack(InputAction.CallbackContext ctx) { }

    #endregion
}
