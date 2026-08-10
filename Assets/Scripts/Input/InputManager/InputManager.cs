using System;
using UnityEngine;
using UnityEngine.InputSystem;

public enum InputType
{
    Mouse_L,
    Mouse_R,
    Move,
    Key_Shift,
    Key_E,
    Key_Q,

    Attack,
    AttackHold,
    Skill,
    SkillHold
}

public class InputManager : BaseManager<InputManager>
{
    public PlayerAction inputActions;
    public PlayerAction InputActions {  get { return inputActions; } }

    public Action<Vector3> On_Move;
    public Action Off_Move;
    public Action On_Attack;
    public Action On_AttackHold;
    public Action On_Skill;
    public Action On_Dash;

    public Action On_Esc_Pressed;
    public Action On_C_Pressed;
    public Action On_B_Pressed;
    public Action On_Enter_Pressed;

    // 属性封装
    public Vector2 MoveInput => inputActions.Player.Move.ReadValue<Vector2>();
    public Vector2 LookInput => inputActions.Player.Look.ReadValue<Vector2>();

    public InputManager() : base()
    {
        inputActions=new PlayerAction();
        inputActions.Enable();
        BindEvent();
    }

    public void BindEvent()
    {
        //玩家操作键绑定
        inputActions.Player.Move.performed += ctx => On_Move?.Invoke(ctx.ReadValue<Vector2>());
        inputActions.Player.Move.canceled += ctx => Off_Move?.Invoke();
        inputActions.Player.Attack.performed += ctx => On_Attack?.Invoke();
        inputActions.Player.AttackHold.performed += ctx => On_AttackHold?.Invoke();
        inputActions.Player.Skill.performed += ctx => On_Skill?.Invoke();
        inputActions.Player.Dash.performed += ctx => On_Dash?.Invoke();

        //UI快捷键绑定
        inputActions.UI.Exit.performed += ctx => On_Esc_Pressed?.Invoke();
        inputActions.UI.C_Key.performed += ctx => On_C_Pressed?.Invoke();
        inputActions.UI.B_Key.performed += ctx => On_B_Pressed?.Invoke();
        inputActions.UI.Enter.performed += ctx => On_Enter_Pressed?.Invoke();
    }

    public void SetPlayerReceivableState(bool receivState)
    {
        if(receivState) 
            inputActions.Player.Enable();   
        else 
            inputActions.Player.Disable();
    }


    
}