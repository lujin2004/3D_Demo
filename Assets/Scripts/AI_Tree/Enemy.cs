using NodeCanvas.BehaviourTrees;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour,IDamagedable
{
    public bool allowRoate=true;
    public bool hasTarget=false;
    public float attackTimer=0;



    public Transform target;
    public BoxCollider weapon;
    public Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {
        if (hasTarget)
        {
            RotateToPlayer(3f);
            if (Vector3.Distance(transform.position, target.position) > 3f)
                animator.SetBool("Move",true);
            else
                animator.SetTrigger("Attack");

        }
    }


    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            hasTarget = true;
            target = other.transform;
        }
    }



    public void RotateToPlayer(float speed)
    {
        if (target == null) return;

        // 计算从敌人指向玩家的方向向量
        Vector3 direction = target.position - transform.position;

        // 关键：将 Y 轴归零，使旋转只发生在水平面上
        direction.y = 0;

        // 如果方向向量太小（重合），不进行旋转
        if (direction == Vector3.zero) return;

        // 计算目标旋转（仅绕 Y 轴）
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        // 使用 Slerp 进行平滑旋转，速度由 speed 控制
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, speed * Time.deltaTime);
    }

    public void SetAllowRoate(int b)
    {
        allowRoate = (b > 0 ? true : false);
    }

    //动画事件
    public void Commend(string commend)
    {
        switch(commend)
        {
            case "MakeDamage":
                weapon.enabled = true;
                break;
            case "MakeDamageEnd":
                weapon.enabled = false;
                break;
        }
    }

    #region
    public void TakeDamage(Transform from, float damage)
    {
        animator.CrossFade("Hit",0.1f);
    }
    public void Died()
    {

    }
    #endregion
}
