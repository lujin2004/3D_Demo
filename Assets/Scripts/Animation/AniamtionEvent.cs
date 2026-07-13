using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AniamtionEvent : MonoBehaviour
{
    private Player player;
    private ComboStateMachine comboStateMachine;
    private MovementStateMachine movementStateMachine;
    public BoxCollider attackDecetion;

    private void Start()
    {
        player = GetComponent<Player>();
        comboStateMachine = player.comboStateMachine;
        movementStateMachine = player.movementStateMachine;
    }

    public void Commend(string method)
    {
        comboStateMachine.AnimationCommend(method);
        movementStateMachine.AnimationCommend(method);
    }

}
