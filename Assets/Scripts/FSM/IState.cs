using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IState 
{
    public void Enter();
    public void HandleInput();
    public void Update();
    public void Exit();

    public void OnAnimationEnter();

    public void OnAnimationExit();

    public void AnimationCommend(string method);
}
