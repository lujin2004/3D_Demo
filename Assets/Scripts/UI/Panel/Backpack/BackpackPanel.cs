using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BackpackPanel : BasePanel
{
    public Toggle weaponTog;
    public Toggle trainingTog;
    public Toggle missionTog;
    public Button btnEsc;

    public TextMeshProUGUI itemName;
    public TextMeshProUGUI itemDescription;

    public GameObject content;
    public GameObject Cell;

    private List<ItemCell> cellList=new List<ItemCell>();
    public override void Hide()
    {
        base.Hide();
        GameManager.Instance.SetMouseLockState(true);
        InputManager.GetInstance().SetPlayerReceivableState(true);
    }


    public override void Show()
    {
        base.Show();
        GameManager.Instance.SetMouseLockState(false);
        InputManager.GetInstance().SetPlayerReceivableState(false);
    }

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        weaponTog.onValueChanged.RemoveListener(TogWeapon);
        trainingTog.onValueChanged.RemoveListener(TogTraining);
        missionTog.onValueChanged.RemoveListener(TogMission);
        btnEsc.onClick.RemoveListener(BtnEsc);
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        weaponTog.onValueChanged.AddListener(TogWeapon);
        trainingTog.onValueChanged.AddListener(TogTraining);
        missionTog.onValueChanged.AddListener(TogMission);
        btnEsc.onClick.AddListener(BtnEsc);
    }

    protected override void Start()
    {
        base.Start();
        UpdateItemPanel(ItemType.WeaponItem);
    }



    public void UpdateItemPanel(ItemType type)
    {
        foreach(var cell in cellList)
            Destroy(cell.gameObject);
        cellList.Clear();

        GameObject obj;
        ItemCell itemCell;
        List<PlayerItemInfo> list;
        list =DataManager.GetInstance().GetPlayerItemInfoListByType(type);
        if (list != null)
        {
            list.Sort((a, b) => a.id.CompareTo(b.id));

            foreach (var item in list)
            {
                obj = Instantiate(Cell, content.transform);
                itemCell = obj.GetComponent<ItemCell>();
                cellList.Add(itemCell);
                itemCell.SetData(item, this);
                Debug.Log(item.id);
            }
        }

    }
    public void UpdateItemInfoPanel(ItemConfig itemConfig)
    {
        itemName.text=itemConfig.itemName;
        itemDescription.text = itemConfig.introduction;
    }



    private void TogWeapon(bool ctx)
    {
        UpdateItemPanel(ItemType.WeaponItem);
    }
    private void TogTraining(bool ctx)
    {
        UpdateItemPanel(ItemType.TrainingItem);
    }
    private void TogMission(bool ctx)
    {
        UpdateItemPanel(ItemType.MissionItem);
    }
    private void BtnEsc()
    {
        UIManager.GetInstance().HidePanel("Backpack/BackpackPanel");
    }

    public override void OnEsc()
    {
        base.OnEsc();
        btnEsc.onClick.Invoke();
    }
}
