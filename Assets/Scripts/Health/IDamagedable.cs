using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDamagedable 
{
    public void TakeDamage(Transform from, float damage);

    public void Died();
}
