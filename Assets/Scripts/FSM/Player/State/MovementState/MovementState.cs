using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovementState : IState
{
    public MovementStateMachine stateMachine;
    public Player player;
    public ReuseableData reuseableData;
    public Animator animator;

    public float rotationSpeed =1;

    public MovementState(MovementStateMachine FSM)
    {
        stateMachine = FSM;
        reuseableData = stateMachine.reusableData;
        player=FSM.player;
        animator=player.animator;
    }
    public virtual void Enter()
    {
        //reuseableData.canRoate=true;
        InputManager.GetInstance().inputActions.Player.Move.started += OnMoveStarted;
        InputManager.GetInstance().inputActions.Player.Move.performed += OnMovePerformed;
        InputManager.GetInstance().inputActions.Player.Move.canceled += OnMoveCanceled;
        InputManager.GetInstance().inputActions.Player.Dash.started += OnDashStarted;
    }

   

    public virtual void Exit()
    {
        InputManager.GetInstance().inputActions.Player.Move.started -= OnMoveStarted;
        InputManager.GetInstance().inputActions.Player.Move.performed-=OnMovePerformed;
        InputManager.GetInstance().inputActions.Player.Move.canceled -= OnMoveCanceled;
        InputManager.GetInstance().inputActions.Player.Dash.started -= OnDashStarted;
    }
    public virtual void HandleInput()
    {

    }

    public virtual void Update()
    {
        GetTargetDirection();
        RotateCharacter();

    }

    public virtual void OnAnimationEnter()
    {

    }

    public virtual void OnAnimationExit()
    {
        
    }
    public Vector2 GetTargetDirection()
    {

        Vector3 cameraForward = player.playerCamera.transform.forward;
        Vector3 cameraRight = player.playerCamera.transform.right;
        cameraForward.y = 0;
        cameraRight.y = 0;
        cameraForward = cameraForward.normalized;
        cameraRight = cameraRight.normalized;

        reuseableData.targetDirection = cameraForward * InputManager.GetInstance().MoveInput.y + cameraRight * InputManager.GetInstance().MoveInput.x;
        reuseableData.targetDirection = reuseableData.targetDirection.normalized;

        return reuseableData.targetDirection;
    }
    public void RotateCharacter()
    {
        if (reuseableData.canRoate)
        {
            if (InputManager.GetInstance().MoveInput == Vector2.zero) return;

            // 计算目标角度（相对于摄像机）
            float targetAngle = Mathf.Atan2(InputManager.GetInstance().MoveInput.x, InputManager.GetInstance().MoveInput.y)
                                * Mathf.Rad2Deg + player.playerCamera.transform.eulerAngles.y;

            // 使用 SmoothDampAngle 平滑旋转
            float newAngle = Mathf.SmoothDampAngle(
                player.transform.eulerAngles.y,
                targetAngle,
                ref rotationSpeed,
                0.1f // 需要定义一个 rotationTime（如 0.1f）
            );

            player.transform.rotation = Quaternion.Euler(0f, newAngle, 0f);
        }
    }
    public virtual void OnMoveStarted(InputAction.CallbackContext context)
    {
        animator.SetBool("hasMoveInput", true);
    }
    public virtual void OnMovePerformed(InputAction.CallbackContext context)
    {

    }
    public virtual void OnMoveCanceled(InputAction.CallbackContext context)
    {
        animator.SetBool("hasMoveInput", false);
        reuseableData.canRun = false;
    }

    public virtual void OnDashStarted(InputAction.CallbackContext context)
    {
        if (reuseableData.canDash)
        {
            if (InputManager.GetInstance().MoveInput == Vector2.zero)
            {
                animator.CrossFade(stateMachine.DashBack, 0.1f);
            }
            else
            {
                reuseableData.canRun = true;
                animator.CrossFade(stateMachine.DashFront, 0.1f);
            }
        }
    }
    


    public void AnimationCommend(string method)
    {
        switch(method)
        {
            case "SetCanDashTrue":
                reuseableData.canDash = true;
                break;
            case "SetCanDashFalse":
                reuseableData.canDash = false;
                break;
            case "SetCanRoateTrue":
                reuseableData.canRoate = true;
                break;
            case "SetCanRoateFalse":
                Debug.Log("eeeee");
                reuseableData.canRoate = false;
                break;
        }
    }
}
