using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class AttackState : ComboState
{
    public AttackState(ComboStateMachine FSM) : base(FSM)
    {
    }

    public override void Enter()
    {
        Debug.Log("Ω¯»ÎAttack");
        Debug.Log(stateMachine.currentCombo.animaName);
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

    public override void OnAttackPerformed(InputAction.CallbackContext context)
    {
        base.OnAttackPerformed(context);
    }

    public override void OnAttackStarted(InputAction.CallbackContext context)
    {
        base.OnAttackStarted(context);
    }

    public override void OnSkillPerformed(InputAction.CallbackContext context)
    {
        base.OnSkillPerformed(context);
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
