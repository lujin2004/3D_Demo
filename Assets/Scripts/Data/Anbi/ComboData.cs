using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObject/安比技能配置", order = 0)]
public class ComboData :ScriptableObject
{
    public string animaName;
    [SerializeField]
    public List<ComboTransition> comboTransitions;

    public ComboData()
    {
    }
   
}
