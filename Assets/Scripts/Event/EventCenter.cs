using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public static class EventCenter
{
    // 存储不带参数的事件
    private static Dictionary<object, Delegate> eventDic = new Dictionary<object, Delegate>();


    #region 添加监听
    public static void AddListener(EventKey eventName, Action action)
    {
        AddHandler(eventName, action);
    }
    public static void AddListener<T1>(EventKey<T1> eventName, Action<T1> action)
    {
        AddHandler(eventName, action);
    }
    public static void AddListener<T1,T2>(EventKey<T1, T2> eventName, Action<T1,T2> action)
    {
        AddHandler(eventName, action);
    }
    public static void AddListener<T1,T2,T3>(EventKey<T1, T2, T3> eventName, Action<T1,T2,T3> action)
    {
        AddHandler(eventName, action);
    }
    #endregion

    #region 移除监听
    public static void RemoveListener(EventKey eventName, Action action)
    {
        RemoveHandler(eventName, action);      
    }
    public static void RemoveListener<T1>(EventKey<T1> eventName, Action<T1> action)
    {
        RemoveHandler(eventName, action);      
    }
    public static void RemoveListener<T1,T2>(EventKey<T1, T2> eventName, Action<T1, T2> action)
    {
        RemoveHandler(eventName, action);      
    }
    public static void RemoveListener<T1,T2,T3>(EventKey<T1, T2, T3> eventName, Action<T1, T2, T3> action)
    {
        RemoveHandler(eventName, action);      
    }
    #endregion

    #region 广播方法
    public static void Broadcast(EventKey eventName)
    {
        if (eventDic.ContainsKey(eventName))
            (eventDic[eventName]as Action)?.Invoke();

    }
    public static void Broadcast<T1>(EventKey<T1> eventName,T1 arg1)
    {
        if (eventDic.ContainsKey(eventName))
            (eventDic[eventName] as Action<T1>)?.Invoke(arg1);

    }
    public static void Broadcast<T1,T2>(EventKey<T1,T2> eventName,T1 arg1,T2 arg2)
    {
        if (eventDic.ContainsKey(eventName))
            (eventDic[eventName] as Action<T1, T2>)?.Invoke(arg1, arg2);

    }
    public static void Broadcast<T1, T2,T3>(EventKey<T1, T2, T3> eventName,T1 arg1,T2 arg2,T3 arg3)
    {
        if (eventDic.ContainsKey(eventName))
            (eventDic[eventName] as Action<T1, T2, T3>)?.Invoke(arg1, arg2, arg3);

    }



    public static void AddHandler(object eventName,Delegate action)
    {
        if (eventDic.ContainsKey(eventName))
            eventDic[eventName] = Delegate.Combine(eventDic[eventName], action);
        else
            eventDic.Add(eventName, action);
    }
    #endregion
    public static void RemoveHandler(object eventName,Delegate action)
    {
        if (eventDic.ContainsKey(eventName))
        {
            eventDic[eventName] =Delegate.Remove(eventDic[eventName], action);
            if (eventDic[eventName] == null)
                eventDic.Remove(eventName);
        }
    }

}
