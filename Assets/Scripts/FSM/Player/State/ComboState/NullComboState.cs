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
        

        stateMachine.currentCombo = stateMachine.nullCombo;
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
        stateMachine.currentCombo = attackTrans.nextCombo;
        animator.CrossFade("Attack1", 0.1f);
        
        
    }

    public override void OnSkillStarted(InputAction.CallbackContext context)
    {
        stateMachine.currentCombo = skillTrans.nextCombo;
        animator.CrossFade("ExSkill", 0.1f);
        
    }

    public override void Update()
    {
        base.Update();
    }
}
