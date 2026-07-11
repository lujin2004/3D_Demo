using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class DashState : MovementState
{
    public DashState(MovementStateMachine FSM) : base(FSM) { }

    public override void Enter()
    {
        Debug.Log("½øÈëDash×´Ì¬");
        base.Enter();

        
        reuseableData.canMove=false;
        reuseableData.canDash=false;
    }

    public override void Exit()
    {
        base.Exit();
        Debug.Log("ÍË³öDash×´Ì¬");
        reuseableData.canMove = true;
        reuseableData.canDash = true;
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
    }

    public override void OnMovePerformed(InputAction.CallbackContext context)
    {
        base.OnMovePerformed(context);

    }

    public override void Update()
    {

        
    }

}
