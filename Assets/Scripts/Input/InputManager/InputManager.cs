using UnityEngine;
using UnityEngine.InputSystem;

public enum InputType
{
    Attack,
    AttackHold,
    Skill,
    SkillHold
}

public class InputManager : BaseManager<InputManager>
{
    public PlayerAction inputActions;
    public PlayerAction InputActions {  get { return inputActions; } }

    public InputManager() : base()
    {
        inputActions=new PlayerAction();
        inputActions.Enable();
    }


    // ÊôÐÔ·â×°
    public Vector2 MoveInput => inputActions.Player.Move.ReadValue<Vector2>();
    public Vector2 LookInput => inputActions.Player.Look.ReadValue<Vector2>();
    public bool Dash => inputActions.Player.Dash.triggered;
}