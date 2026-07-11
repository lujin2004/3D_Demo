using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MonoMgr : BaseManager<MonoMgr>
{
    public MonoController controller;

    public MonoMgr()
    {
        GameObject obj = new GameObject("MonoController");
        controller=obj.AddComponent<MonoController>();
    }

    public void AddUpdateListener(UnityAction action)
    {
        controller.AddUpdateLisener(action);
    }

    public void RemoveUpdateListener(UnityAction action)
    {
        controller.RemoveUpdateLisener(action);
    }

    public Coroutine StartCoroutine(IEnumerator routine)
    {
        return controller.StartCoroutine(routine);
    }
}
