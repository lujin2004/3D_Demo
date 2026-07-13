using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class IdleState : MovementState
{
    public IdleState(MovementStateMachine FSM):base(FSM)
    {

    }

    public override void Enter()
    {
        base.Enter();
        reuseableData.canRoate = true;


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
    public override void Update()
    {
        base.Update();

    }
    public override void OnDashStarted(InputAction.CallbackContext context)
    {
        base.OnDashStarted(context);
    }

    public override void OnMoveCanceled(InputAction.CallbackContext context)
    {
        base.OnMoveCanceled(context);
    }

    public override void OnMoveStarted(InputAction.CallbackContext context)
    {
        base.OnMoveStarted(context);
        stateMachine.TranslateState(stateMachine.moveStartState);
    }

    


}
