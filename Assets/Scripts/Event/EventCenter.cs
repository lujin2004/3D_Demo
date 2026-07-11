using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EventCenter:BaseManager<EventCenter> 
{
    // 存储不带参数的事件
    private static Dictionary<string, UnityAction> eventDic = new Dictionary<string, UnityAction>();

    /// <summary>
    /// 添加事件监听
    /// </summary>
    /// <param name="eventName">事件名</param>
    /// <param name="action">方法名</param>
    public void AddListener(string eventName, UnityAction action)
    {
        if (eventDic.ContainsKey(eventName))
            eventDic[eventName] += action;
        else
            eventDic.Add(eventName, action);
    }

    /// <summary>
    /// 移除事件监听
    /// </summary>
    /// <param name="eventName"></param>
    /// <param name="action"></param>
    public void RemoveListener(string eventName, UnityAction action)
    {
        if (eventDic.ContainsKey(eventName))
        {
            eventDic[eventName] -= action;
            if (eventDic[eventName] == null)
                eventDic.Remove(eventName);
        }
    }

    public void EventTrigger(string eventName)
    {
        if (eventDic.ContainsKey(eventName))
            eventDic[eventName]?.Invoke();
        else
            Debug.LogWarning($"事件 [{eventName}] 没有被监听");
    }

    public void Clear()
    {
        eventDic.Clear();
    }
}
