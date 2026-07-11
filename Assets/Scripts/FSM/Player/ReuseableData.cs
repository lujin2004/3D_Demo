using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReuseableData
{
    public BufferInput bufferInputs= new BufferInput();
    public float bufferInputDuration = 0.2f;

    public Vector3 currentCameraDirection;
    public Vector3 targetDirection;
    public Vector3 currentDirection;

    public float moveRotationSpeed;

    public bool canMove=true;
    public bool canDash=true;
    public bool canRoate=true;
    public bool canRun;
    public bool isEvade;

    public bool canAttack=true;
    public bool canSkill=true;
    public bool canSkillPerfect=false;

}
