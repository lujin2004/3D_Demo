using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationDetection : StateMachineBehaviour
{
    Player player;

    public enum StateType
    {
        None,
        Idle,
        MoveStart,
        Move,
        MoveEnd,
        Dash,
        Attack,
        Skill,
    }
    public StateType type;
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        player=animator.GetComponent<Player>();
        player.OnAnimationTranslaEnter(type);
    }


    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        player = animator.GetComponent<Player>();
        player.OnAnimationExit();

    }

}
