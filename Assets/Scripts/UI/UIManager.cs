using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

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
            GameObject.Destroy(panelDic[name].gameObject);
            panelDic.Remove(name);
        }

    }
    //获取面板
    public T GetPanel<T>(string name) where T : BasePanel
    {
        if(panelDic.ContainsKey(name))
            return panelDic[name] as T;
        return null;
    }
}
