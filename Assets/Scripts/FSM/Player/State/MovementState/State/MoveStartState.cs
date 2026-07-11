using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MoveStartState : MovementState
{
    public MoveStartState(MovementStateMachine FSM) : base(FSM)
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

    public override void OnMoveStarted(InputAction.CallbackContext context)
    {
        base.OnMoveStarted(context);
    }

    public override void Update()
    {
        base.Update();
    }


}
