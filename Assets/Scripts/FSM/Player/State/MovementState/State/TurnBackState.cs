using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class TurnBackState : MovementState
{
    public TurnBackState(MovementStateMachine FSM) : base(FSM) { }

    public override void Enter()
    {
        Debug.Log("进入TurnBack状态");
        base.Enter();
        reuseableData.canRoate = false;
        animator.CrossFade(stateMachine.TurnBack, 0.1f);
    }

    public override void Exit()
    {
        Debug.Log("退出TurnBack状态");
        base.Exit();
        reuseableData.canRoate = true;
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
        Debug.Log("退出TurnBack动画");
        stateMachine.TranslateState(stateMachine.moveState);
    }

    public override void OnDashStarted(InputAction.CallbackContext context)
    {
        base.OnDashStarted(context);
    }

    public override void OnMoveCanceled(InputAction.CallbackContext context)
    {
        base.OnMoveCanceled(context);
        stateMachine.TranslateState(stateMachine.moveEndState);
    }

    public override void OnMovePerformed(InputAction.CallbackContext context)
    {
        base.OnMovePerformed(context);
    }

    public override void OnMoveStarted(InputAction.CallbackContext context)
    {
        base.OnMoveStarted(context);
    }

    public override void Update()
    {
        GetTargetDirection();
        if (reuseableData.canRoate)
        {
            RotateCharacter();
            
        }
    }
}
