using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ComboStateMachine : StateMachine
{
    public AttackState attackState;
    public NullComboState nullComboState;

    public ComboData currentCombo;
    public ComboData nullCombo;
    public List<ComboData> comboDatas;

    public ComboStateMachine(Player player) : base(player)
    {
        attackState=new AttackState(this);
        nullComboState = new NullComboState(this);
        
        comboDatas = ResMgr.GetInstance().Load<ComboMap>("Data/AnbiComboMap").comboDatas;
        Debug.Log(comboDatas.Count);
        foreach (ComboData data in comboDatas)
        {
            if (data.animaName == "Null")
            {
                currentCombo = data;
                nullCombo = data;

            }
        }

    }

    public  void TranslateState(IState state,ComboData comboData)
    {
        base.TranslateState(state);
    }
    public override void Update()
    {
        base.Update();

    }
}
