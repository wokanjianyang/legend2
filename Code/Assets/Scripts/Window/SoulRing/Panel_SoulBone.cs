using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Game;
using Game.Data;
using UnityEngine;
using UnityEngine.UI;

public class Panel_SoulBone : MonoBehaviour
{
    public Transform Tf_Item_List;
    private List<Item_SoulBone> items;

    public Transform Tf_Atr_List;
    private List<Forge_Atr_Item> AtrList;

    public Transform Tf_Akt_Lp_List;
    private List<Item_Atr_Loop> LpAtrList;

    public Text txt_Level;
    public Text Txt_Fee;

    public Button Btn_Ok;

    private SoulBoneConfig CurrentConfig = null;

    private void Awake()
    {
        items = Tf_Item_List.GetComponentsInChildren<Item_SoulBone>().ToList();
        AtrList = Tf_Atr_List.GetComponentsInChildren<Forge_Atr_Item>().ToList();
        LpAtrList = Tf_Akt_Lp_List.GetComponentsInChildren<Item_Atr_Loop>().ToList();

        Btn_Ok.onClick.AddListener(OnOk);
    }

    // Start is called before the first frame update
    void Start()
    {
        this.Init();

        for (int i = 0; i < items.Count; i++)
        {
            var item = items[i];
            items[i].toggle.onValueChanged.AddListener((isOn) =>
            {
                ShowItem(item);
            });
        }

        this.ShowItem(items[0]);
    }



    private void Init()
    {
        ToggleGroup toggleGroup = Tf_Item_List.GetComponent<ToggleGroup>();

        List<SoulBoneConfig> configs = SoulBoneConfigCategory.Instance.GetAll().Select(m => m.Value).ToList();

        for (int i = 0; i < items.Count; i++)
        {
            SoulBoneConfig config = configs[i];
            Item_SoulBone box = items[i];

            box.Init(toggleGroup, config);
        }
    }

    private void ShowItem(Item_SoulBone currentItem)
    {
        User user = User_Data_Manager.Data;

        SoulBoneConfig config = currentItem.Config;
        this.CurrentConfig = config;

        long currentLevel = user.GetSoulRingLevel(config.Id);
        int exLevel = (int)user.AttributeBonus.CalPanelAtr(AttributeEnum.SoulRingLevel);
        int exPercent = (int)user.AttributeBonus.CalPanelAtr(AttributeEnum.SoulRingIncrea);

        long maxRingLevel = user.GetSoulRingLimit();

        currentItem.SetContent(currentLevel + exLevel);

        if (exLevel > 0)
        {
            this.txt_Level.text = string.Format("等级（Lv{0}+{1}）", currentLevel, exLevel);
        }
        else
        {
            this.txt_Level.text = string.Format("等级（Lv{0}）", currentLevel);
        }

        //attr
        for (int i = 0; i < AtrList.Count; i++)
        {
            if (i < config.AtrIdList.Length)
            {
                AtrList[i].gameObject.SetActive(true);
                AtrList[i].SetContent(config.AtrIdList[i], config.AtrVueList[i] * currentLevel, exPercent, config.AtrVueList[i]);
            }
            else
            {
                AtrList[i].gameObject.SetActive(false);
            }
        }

        for (int i = 0; i < LpAtrList.Count; i++)
        {
            if (i < config.LpAtrIdList.Length)
            {
                int attrId = config.LpAtrIdList[i];
                double atrVue = config.LpAtrVueList[i];
                int rv = config.LpAtrVueRequire[i];

                LpAtrList[i].SetContent(attrId, atrVue, rv, currentLevel + exLevel);
                LpAtrList[i].gameObject.SetActive(true);
            }
            else
            {
                LpAtrList[i].gameObject.SetActive(false);
            }
        }

        long total = user.GetBagItemCount(config.ItemId);
        long needNumber = GetNeedNumber(currentLevel);

        string color = total >= needNumber ? "#FFFF00" : "#FF0000";

        if (currentLevel < maxRingLevel)
        {
            Txt_Fee.text = string.Format("消耗{4}<color={0}>{1}</color> /{2} (满级：{3})", color, total, needNumber, maxRingLevel, config.Name);
        }
        else
        {
            Txt_Fee.text = "已满级";
        }

        if (total >= needNumber && currentLevel < maxRingLevel)
        {
            Btn_Ok.gameObject.SetActive(true);
        }
        else
        {
            Btn_Ok.gameObject.SetActive(false);
        }
    }

    private long GetNeedNumber(long level)
    {
        return 1;
    }



    public void OnOk()
    {
        Item_SoulBone currentItem = items.Where(m => m.toggle.isOn).FirstOrDefault();
        SoulBoneConfig config = currentItem.Config;

        User user = User_Data_Manager.Data;
        long currentLevel = user.GetSoulRingLevel(config.Id);

        long total = user.GetBagItemCount(config.ItemId);
        long needCount = GetNeedNumber(currentLevel);

        if (total < needCount)
        {
            GameProcessor.Inst.EventCenter.Raise(new ShowGameMsgEvent() { Content = "魂骨数量不足", ToastType = ToastTypeEnum.Failure });
            return;
        }

        GameProcessor.Inst.EventCenter.Raise(new SystemUseEvent()
        {
            Type = ItemType.Material,
            ItemId = config.ItemId,
            Quantity = needCount
        });
        user.AddSoulBoneLevel(config.Sid);

        this.ShowItem(currentItem);
        GameProcessor.Inst.UpdateInfo();
    }
}
