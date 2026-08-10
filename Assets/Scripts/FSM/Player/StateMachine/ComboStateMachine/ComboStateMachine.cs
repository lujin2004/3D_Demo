using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ComboStateMachine : StateMachine
{
    public AttackState attackState;
    public NullComboState nullComboState;

    public ComboData currentCombo;
    public ComboData nullCombo;
    public List<ComboData> comboMapDatas;

    public ComboStateMachine(Player player) : base(player)
    {
        attackState=new AttackState(this);
        nullComboState = new NullComboState(this);
        
        comboMapDatas = ResMgr.GetInstance().Load<ComboMap>("Data/AnbiComboMap").comboDatas;
        Debug.Log("加载技能表" + comboMapDatas is null);
        nullCombo = comboMapDatas[0];
        currentCombo= comboMapDatas[0];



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
