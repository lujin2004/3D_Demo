using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class ComboState : IState
{

    public ComboStateMachine stateMachine;
    public Player player;
    public BoxCollider weapon;
    public ReuseableData reuseableData;
    public Animator animator;

    public ComboTransition attackTrans;
    public ComboTransition attackHoldTrans;
    public ComboTransition skillTrans;
    public ComboTransition skillHoldTrans;


    public ComboState(ComboStateMachine FSM)
    {
        stateMachine = FSM;
        reuseableData = stateMachine.reusableData;
        player = FSM.player;
        animator = player.animator;

    }
    public virtual void Enter()
    {

        InputManager.GetInstance().inputActions.Player.Attack.performed += OnAttackStarted;
        InputManager.GetInstance().inputActions.Player.AttackHold.performed += OnAttackPerformed;
        InputManager.GetInstance().inputActions.Player.Skill.performed += OnSkillStarted;
        InputManager.GetInstance().inputActions.Player.SkillHold.performed += OnSkillPerformed;
          
            
        //获取所有下一连击的数据
        foreach (ComboTransition data in stateMachine.currentCombo.comboTransitions)
        {
            switch (data.reciveInputType)
            {
                case InputType.Attack:
                    attackTrans = data;
                    break;
                case InputType.AttackHold:
                    attackHoldTrans = data;
                    break;
                case InputType.Skill:
                    skillTrans = data;
                    break;
                case InputType.SkillHold:
                    skillHoldTrans = data;
                    break;
            }
        }
        
    }

    public virtual void Exit()
    {
        InputManager.GetInstance().inputActions.Player.Attack.performed -= OnAttackStarted;
        InputManager.GetInstance().inputActions.Player.AttackHold.performed -= OnAttackPerformed;
        InputManager.GetInstance().inputActions.Player.Skill.performed -= OnSkillStarted;
        InputManager.GetInstance().inputActions.Player.SkillHold.performed -= OnSkillPerformed;

        MonoMgr.GetInstance().RemoveUpdateListener(ReadAttackHold);
        MonoMgr.GetInstance().RemoveUpdateListener(ReadSkill);
        MonoMgr.GetInstance().RemoveUpdateListener(ReadSkillHold);
    }

    public virtual void HandleInput()
    {

    }

    public virtual void OnAnimationEnter()
    {

    }

    public virtual void OnAnimationExit()
    {

    }

    public virtual void Update()
    {
        
    }

    #region 预输入处理
    public virtual void OnAttackStarted(InputAction.CallbackContext context)
    {
        AddBufferInput(InputType.Attack);
    }
    public virtual void OnAttackPerformed(InputAction.CallbackContext context)
    {
        AddBufferInput(InputType.AttackHold);
    }
    public virtual void OnSkillStarted(InputAction.CallbackContext context)
    {
        AddBufferInput(InputType.Skill);
    }
    public virtual void OnSkillPerformed(InputAction.CallbackContext context)
    {
        AddBufferInput(InputType.SkillHold);
    }

    
    public void AddBufferInput(InputType type)
    {
        reuseableData.bufferInputs.type = type;
        reuseableData.bufferInputs.time = Time.time;
            
        return;
    }
    public void ConsumeBufferedInput(InputType type, UnityAction action)
    {
        

        BufferInput buffer = reuseableData.bufferInputs;

        if (Time.time - buffer.time > reuseableData.bufferInputDuration)
        {
            return;
        }

        if (reuseableData.bufferInputs.type == type)
        {
            action.Invoke();
        }
    }
    #endregion

    #region 动画事件实现输入窗口设置

    public void AnimationCommend(string method)
    {
        switch(method)
        {
            case "ReadAttack":
                ConsumeBufferedInput(attackTrans.reciveInputType, () =>
                { 
                    animator.CrossFade(attackTrans.nextCombo.animaName, 0.1f);
                    stateMachine.currentCombo = attackTrans.nextCombo;
                });
                break;
            case "ReadAttackHoldStart":
                MonoMgr.GetInstance().AddUpdateListener(ReadAttackHold);
                break;
            case "ReadSkillStart":
                MonoMgr.GetInstance().AddUpdateListener(ReadSkill);
                break;
            case "ReadSkillHoldStart":
                MonoMgr.GetInstance().AddUpdateListener(ReadSkillHold);
                break;
            case "ReadAttackHoldEnd":
                MonoMgr.GetInstance().RemoveUpdateListener(ReadAttackHold);
                break;
            case "ReadSkillEnd":
                MonoMgr.GetInstance().RemoveUpdateListener(ReadSkill);
                break;
            case "ReadSkillHoldEnd":
                MonoMgr.GetInstance().RemoveUpdateListener(ReadSkillHold);
                break;
            case "SetWeaponEnable":
                player.weapon.enabled = true;
                break;
            case "SetWeaponDisable":
                player.weapon.enabled = false;
                break;
            case "TurnTarget":
                TurnTarget();
                break;
        }
    }

    public void TurnTarget()
    {

    }

    public void ReadAttackHold()
    {
        ConsumeBufferedInput(attackHoldTrans.reciveInputType, () => 
        { 
            animator.CrossFade(attackHoldTrans.nextCombo.animaName, 0.1f);
            stateMachine.currentCombo = attackHoldTrans.nextCombo;
        });
    }
    public void ReadSkill()
    {
        ConsumeBufferedInput(skillTrans.reciveInputType, () => 
        { 
            animator.CrossFade(skillTrans.nextCombo.animaName, 0.1f); 
            stateMachine.currentCombo = skillTrans.nextCombo;
        });
    }

    public void ReadSkillHold()
    {
        ConsumeBufferedInput(skillHoldTrans.reciveInputType, () => 
        { 
            animator.CrossFade(skillHoldTrans.nextCombo.animaName, 0.1f); 
            stateMachine.currentCombo = skillHoldTrans.nextCombo;
        });
    }



    #endregion
}
