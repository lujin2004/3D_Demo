using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class NullComboState : ComboState
{
    public NullComboState(ComboStateMachine FSM) : base(FSM)
    {
    }

    public override void Enter()
    {
        Debug.Log("Ω¯»ÎNull");

        stateMachine.currentCombo = stateMachine.nullCombo;
        base.Enter();
        Debug.Log(stateMachine.currentCombo.animaName);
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
        animator.CrossFade("Attack1", 0.1f);
        stateMachine.currentCombo = attackTrans.nextCombo;
        
    }

    public override void OnSkillStarted(InputAction.CallbackContext context)
    {
        
        animator.CrossFade("ExSkill", 0.1f);
        stateMachine.currentCombo = skillTrans.nextCombo;
    }

    public override void Update()
    {
        base.Update();
    }
}
