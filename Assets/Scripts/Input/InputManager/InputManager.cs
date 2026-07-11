using UnityEngine;
using UnityEngine.InputSystem;

public enum InputType
{
    Attack,
    AttackHold,
    Skill,
    SkillHold
}
public class InputManager : MonoBehaviour
{
    public PlayerAction inputActions;
    public PlayerAction InputActions {  get { return inputActions; } }
    public static InputManager instance;

    private void Awake()
    {
        // 单例初始化
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // 可选：跨场景保持
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // 实例化 InputActions
        if (inputActions == null)
            inputActions = new PlayerAction();
    }

    private void OnEnable()
    {
        // 【关键】启用所有输入动作
        inputActions?.Enable();
    }

    private void OnDisable()
    {
        // 禁用输入动作，释放资源
        inputActions?.Disable();
    }


    // 属性封装
    public Vector2 MoveInput => inputActions.Player.Move.ReadValue<Vector2>();
    public Vector2 LookInput => inputActions.Player.Look.ReadValue<Vector2>();
    public bool Dash => inputActions.Player.Dash.triggered;
}