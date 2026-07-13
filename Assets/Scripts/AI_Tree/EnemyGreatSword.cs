using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGreatSword : Enemy
{
    // Start is called before the first frame update


    // Update is called once per frame

    public void SetAttackCoolDown()
    {
        attackTimer = 10f;
    }
}
