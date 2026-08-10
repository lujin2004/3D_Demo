using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using static PlayerAnimationDetection;

public class Player : MonoBehaviour,IDamagedable
{
    public int maxHealth;
    public float currentHealth;

    public GameObject cameraRoot;
    public GameObject characterModel;
    public BoxCollider weapon;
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

        currentHealth = maxHealth;


    }

    private void Start()
    {
        movementStateMachine.TranslateState(movementStateMachine.idleState);
        comboStateMachine.TranslateState(comboStateMachine.nullComboState);
    }

    private void Update()
    {
        
        movementStateMachine.Update();
        comboStateMachine.Update();

            Vector3 vector3 = new Vector3(0, -1f, 0);
          //  controller.Move(vector3 * Time.deltaTime);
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

    #region IDamagedable接口实现

    public void TakeDamage(Transform from, float damage)
    {
        Vector3 dirToEnemy = from.position - transform.position;
        dirToEnemy.y = 0; // 只关心水平朝向
        dirToEnemy.Normalize();

        Vector3 playerForward = transform.forward;
        playerForward.y = 0;
        playerForward.Normalize();

        float angle = Vector3.Angle(playerForward, dirToEnemy);

        // 如果夹角小于阈值（如90°），则在身前；否则在身后
        if( angle < 90f)
        {
            animator.CrossFade("HitFront", 0.1f);
        }
        else
            animator.CrossFade("HitBack", 0.1f);

        currentHealth -= damage;
        
        EventCenter.Broadcast<float,int>(Events.playerHitted,currentHealth,maxHealth);
        if (currentHealth <= 0)
        {
            Died();
            EventCenter.Broadcast(Events.playerDied);
        }
    }
    public void Died()
    {
        animator.CrossFade("Die", 0.1f);
        controller.enabled = false;
        Invoke("ReStart", 3f);  
    }

    public void ReStart()
    {
        SceneMgr.GetInstance().LoadSenceAsyn("CityScene", null);
    }

    #endregion
}
