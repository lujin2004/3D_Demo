using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ItemCell:MonoBehaviour
{
    public PlayerItemInfo itemInfo;
    private ItemConfig itemConfig;

    public Image icon;
    public TextMeshProUGUI num;
    private Button button;

    private BackpackPanel panel;

    private void Awake()
    {
        button=transform.GetComponent<Button>();
    }
    void Start()
    {
        button.onClick.AddListener(OnClick);
    }
    void OnDisable()
    {
        button.onClick.RemoveListener(OnClick);
    }
    public void SetData(PlayerItemInfo itemInfo,BackpackPanel panel)
    {
        this.itemInfo = itemInfo;
        this.panel = panel;
        itemConfig = DataManager.GetInstance().GetItemConfig(itemInfo.id);
        icon.sprite = itemConfig.icon;
        num.text = itemInfo.num.ToString();
    }
    public void OnClick()
    {
        panel.UpdateItemInfoPanel(itemConfig);
    }
}
