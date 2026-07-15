using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public enum E_UI_Layer
{
    Bot,
    Mid,
    Top,
    System
}


public class UIManager : BaseManager<UIManager>
{
    private Dictionary<string,BasePanel>panelDic=new Dictionary<string,BasePanel>();

    public Stack<BasePanel> panelStack=new Stack<BasePanel>();

    public Transform canvas;

    private Transform bot;
    private Transform mid;
    private Transform top;
    private Transform system;

    public UIManager()
    {
        //动态创建画布
        GameObject obj= ResMgr.GetInstance().Load<GameObject>("UI/Canvas");
        canvas = obj.transform;
        GameObject.DontDestroyOnLoad(obj);

        //找到层
        bot = canvas.Find("Bot");
        mid = canvas.Find("Mid");
        top = canvas.Find("Mid");
        system=canvas.Find("System");

        //动态创建EventSystem
        obj = ResMgr.GetInstance().Load<GameObject>("UI/EventSystem");

        InputManager.GetInstance().InputActions.UI.Exit.performed += OnExit;
        InputManager.GetInstance().InputActions.UI.C_Key.performed += OnC_Key;
        InputManager.GetInstance().InputActions.UI.B_Key.performed += OnB_Key;
        InputManager.GetInstance().InputActions.UI.Enter.performed += OnEnter;

        GameObject.DontDestroyOnLoad(obj);
    }


    /// <summary>
    /// 显示面板
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="name">要显示的面板名</param>
    /// <param name="layer">面板要显示在哪层</param>
    /// <param name="callback">面板显示后延时执行的后续步骤</param>
    public void ShowPanel<T>(string name,E_UI_Layer layer = E_UI_Layer.Mid, UnityAction<T> callback=null)where T : BasePanel
    {
        if (panelDic.ContainsKey(name))
        {
            if (callback != null)   
                callback(panelDic[name] as T);

            panelDic[name].Show();

            panelStack.Push(panelDic[name]);
            return;
        }

        
        ResMgr.GetInstance().LoadAsync<GameObject>("UI/" + name, (obj) =>
        {
            Transform father = bot;

            switch (layer)
            {
                case E_UI_Layer.Bot:
                    father = bot;
                    break;
                case E_UI_Layer.Mid:
                    father = mid;
                    break;
                case E_UI_Layer.Top:
                    father = top;
                    break;
                case E_UI_Layer.System:
                    father = system;
                    break;
            }
            //设置父对象，相对位置，大小，偏移
            obj.transform.SetParent(father);

            obj.transform.localPosition = Vector3.zero;
            obj.transform.localScale = Vector3.one;

            (obj.transform as RectTransform).offsetMax = Vector3.zero;
            (obj.transform as RectTransform).offsetMin = Vector3.zero;

            T panel = obj.GetComponent<T>();

            if (panel != null&&callback!=null)
                callback(panel);

            panel.Show();

            //存储面板
            panelDic.Add(name, panel);
            Debug.Log("添加字典 "+panelDic[name]);
            panelStack.Push(panel);
            Debug.Log("压栈 " + panelStack.Peek());
        });
    }
    
    /// <summary>
    /// 隐藏面板
    /// </summary>
    /// <param name="name"></param>
    public void HidePanel(string name) 
    {
        if (panelDic.ContainsKey(name))
        {
            panelDic[name].Hide();
            panelStack.Pop();
        }

    }
    //获取面板
    public T GetPanel<T>(string name) where T : BasePanel
    {
        if(panelDic.ContainsKey(name))
            return panelDic[name] as T;
        return null;
    }

    #region 监听方法
    private void OnExit(InputAction.CallbackContext ctx) { panelStack.Peek().OnExit(ctx); }
    private void OnC_Key(InputAction.CallbackContext ctx) { panelStack.Peek().OnC_Key(ctx); }
    private void OnB_Key(InputAction.CallbackContext ctx) { panelStack.Peek().OnB_Key(ctx); }
    private void OnEnter(InputAction.CallbackContext ctx) { panelStack.Peek().OnEnter(ctx); }
    #endregion
}
