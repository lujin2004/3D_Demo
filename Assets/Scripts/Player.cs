using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using static PlayerAnimationDetection;

public class Player : MonoBehaviour
{
    public GameObject playerCamera;
    public GameObject character;
    public Animator animator;
    private CharacterController controller;

    public MovementStateMachine movementStateMachine;
    public ComboStateMachine comboStateMachine;
    public ReuseableData reuseableData;

    private float verticalSpeed;
    [SerializeField] private float gravityScale = 4f;
    [SerializeField] private float groundSnapForce = -1f;

    private void Awake()
    {
        animator=GetComponent<Animator>();
        controller=GetComponent<CharacterController>();

        reuseableData = new ReuseableData();
        movementStateMachine =new MovementStateMachine(this);
        comboStateMachine =new ComboStateMachine(this);

        
    }

    private void Start()
    {

        animator.CrossFade("Idle", 0.1f);
        comboStateMachine.TranslateState(comboStateMachine.nullComboState);
    }

    private void Update()
    {
        
        movementStateMachine.Update();
        comboStateMachine.Update();

            Vector3 vector3 = new Vector3(0, -1f, 0);
            controller.Move(vector3 * Time.deltaTime);
            verticalSpeed += Physics.gravity.y * gravityScale * Time.deltaTime;

    }

    #region 动画驱动状态机转换
    public void OnAnimationTranslaEnter(StateType type)
    {
        switch (type)
        {
            case StateType.Idle:
                comboStateMachine.TranslateState(comboStateMachine.nullComboState);
                movementStateMachine.TranslateState(movementStateMachine.idleState);
                break;
            case StateType.Move:
                comboStateMachine.TranslateState(comboStateMachine.nullComboState);
                movementStateMachine.TranslateState(movementStateMachine.moveState);
                break;
            case StateType.MoveStart:
                comboStateMachine.TranslateState(comboStateMachine.nullComboState);
                movementStateMachine.TranslateState(movementStateMachine.moveStartState);
                break;
            case StateType.MoveEnd:
                comboStateMachine.TranslateState(comboStateMachine.nullComboState);
                movementStateMachine.TranslateState(movementStateMachine.moveEndState);
                break;
            case StateType.Dash:
                comboStateMachine.TranslateState(comboStateMachine.nullComboState);
                movementStateMachine.TranslateState(movementStateMachine.dashState);
                break;
            case StateType.Attack:
                movementStateMachine.TranslateState(movementStateMachine.nullMovementState);
                comboStateMachine.TranslateState(comboStateMachine.attackState);
                break;
        }
    }

    public void OnAnimationExit() 
    { 
        movementStateMachine.OnAnimationExit();
    }
    #endregion

    #region 战斗状态攻击时敌人锁定

    #endregion
}
