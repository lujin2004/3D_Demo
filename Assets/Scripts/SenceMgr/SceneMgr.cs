using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class SceneMgr : BaseManager<SceneMgr>
{
    public void LoadSenceAsyn(string name, UnityAction action)
    {
        MonoMgr.GetInstance().StartCoroutine(ReallyLoadSenceAsync(name, action));
    }

    private IEnumerator ReallyLoadSenceAsync(string name, UnityAction action)
    {
        AsyncOperation ao=SceneManager.LoadSceneAsync(name);

        yield return ao;

        action();
    }
}
