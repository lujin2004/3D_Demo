using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementStateMachine : StateMachine
{
    public IdleState idleState;
    public MoveStartState moveStartState;
    public MoveState moveState;
    public MoveEndState moveEndState;
    public TurnBackState turnBackState;
    public DashState dashState;
    public NullMovementState nullMovementState;

    public int Idle;
    public int WalkStart;
    public int Walk;
    public int WalkEnd;
    public int Run;
    public int RunEnd;
    public int TurnBack;
    public int DashBack;
    public int DashFront;


    public MovementStateMachine(Player player):base(player)
    {
        idleState=new IdleState(this);
        moveStartState=new MoveStartState(this);
        moveState=new MoveState(this);
        moveEndState=new MoveEndState(this);
        turnBackState=new TurnBackState(this);
        dashState=new DashState(this);
        nullMovementState=new NullMovementState(this);

        Idle = Animator.StringToHash("Idle");
        WalkStart = Animator.StringToHash("WalkStart");
        Walk = Animator.StringToHash("Walk");
        WalkEnd = Animator.StringToHash("WalkEnd");
        Run = Animator.StringToHash("Run");
        RunEnd = Animator.StringToHash("RunEnd");
        TurnBack = Animator.StringToHash("TurnBack");
        DashBack = Animator.StringToHash("DashBack");
        DashFront = Animator.StringToHash("DashFront");

    }

}
