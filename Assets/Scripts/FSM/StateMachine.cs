using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateMachine 
{
    public IState currentstate;
    public IState laststate;
    public Player player;
    public ReuseableData reusableData;

    public StateMachine(Player player)
    {
        this.player = player;
        reusableData=player.reuseableData;
    }


    public virtual void TranslateState(IState state)
    {

        if (currentstate != null)
        {
            currentstate.Exit();
            laststate = currentstate;
        }
        currentstate = state;
        currentstate.Enter();
    }

    public virtual void HandleInput()
    {
        currentstate.HandleInput();
    }

    public virtual void Update()
    {
        currentstate.Update();
    }

    public virtual void OnAnimationEnter()
    {
        currentstate.OnAnimationEnter();
    }

    public virtual void OnAnimationExit()
    {
        currentstate.OnAnimationExit();
    }

    public virtual void AnimationCommend(string method)
    {
        currentstate.AnimationCommend(method);
    }

}
