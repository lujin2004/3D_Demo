using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SkillState : ComboState
{
    public SkillState(ComboStateMachine FSM) : base(FSM)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void HandleInput()
    {
        base.HandleInput();
    }

    public override void OnAnimationEnter()
    {
        base.OnAnimationEnter();
    }

    public override void OnAnimationExit()
    {
        base.OnAnimationExit();
    }

    public override void OnAttackStarted(InputAction.CallbackContext context)
    {
        base.OnAttackStarted(context);
    }

    public override void OnSkillStarted(InputAction.CallbackContext context)
    {
        base.OnSkillStarted(context);
    }

    public override void Update()
    {
        base.Update();
    }
}
