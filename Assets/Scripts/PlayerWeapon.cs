using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Enemy")) return;

        Enemy enemy= other.GetComponent<Enemy>();
        enemy.animator.CrossFade("Hit", 0.1f);
        Debug.Log("¥ÚµΩ¡À");
    }
}
