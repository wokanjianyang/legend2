using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Game;
using UnityEngine;
using UnityEngine.UI;

public class Dialog_Seal_Copy : MonoBehaviour
{
    public Button Btn_Close;

    public Button Btn_Start_1;
    public Text Txt_Info_1;

    public Button Btn_Start_2;
    public Text Txt_Info_2;

    public Button Btn_Start_3;
    public Text Txt_Info_3;

    public Toggle tg_Auto;

    public int Order => (int)ComponentOrder.Dialog;

    void Awake()
    {
        this.Btn_Close.onClick.AddListener(OnClick_Close);

        this.Btn_Start_1.onClick.AddListener(() => { StartCopy(0); });
        this.Btn_Start_2.onClick.AddListener(() => { StartCopy(1); });
        this.Btn_Start_3.onClick.AddListener(() => { StartCopy(2); });
    }

    private void Start()
    {
        tg_Auto.onValueChanged.AddListener((isOn) =>
        {
            AppHelper.SetData.Seal_Auto = isOn;
            User_Data_Manager.SettingSave();
        });

        tg_Auto.isOn = AppHelper.SetData.Seal_Auto;

        User user = User_Data_Manager.Data;
        user.LegacyData.Check();
    }

    void OnEnable()
    {
        Show();
    }

    public void Show()
    {
        User user = User_Data_Manager.Data;

        long cp = user.GetAchievementProgeress(AchievementProType.Seal);

        int maxId = MonsterSealConfigCategory.Instance.GetAll().Select(m => m.Value.EndLevel).Max();

        if (cp <= 1)
        {
            Btn_Start_1.gameObject.SetActive(false);
            Txt_Info_1.text = "没有挑战记录";
        }
        else
        {
            Btn_Start_1.gameObject.SetActive(true);
            Txt_Info_1.text = (cp - 1) + "层（上一难度）";
        }

        if (cp <= 0)
        {
            Btn_Start_2.gameObject.SetActive(false);
            Txt_Info_2.text = "没有挑战记录";
        }
        else
        {
            Btn_Start_2.gameObject.SetActive(true);
            Txt_Info_2.text = Math.Max(cp, 1) + "层（当前难度）";
        }


        if (cp < maxId)
        {
            Btn_Start_3.gameObject.SetActive(true);
            Txt_Info_3.text = (cp + 1) + "层（新难度）";
        }
        else
        {
            Btn_Start_3.gameObject.SetActive(false);
            Txt_Info_3.text = "已达上限";
        }
    }

    private void StartCopy(int type)
    {
        this.gameObject.SetActive(false);

        User user = User_Data_Manager.Data;

        AppHelper.SealMapId = type;

        //判断卷轴
        long c = user.GetBagItemCount(ItemHelper.Seal_Ticket);
        if (c <= 0)
        {
            GameProcessor.Inst.EventCenter.Raise(new ShowGameMsgEvent() { Content = "铭文卷轴数量不足", ToastType = ToastTypeEnum.Failure });
        }
        else
        {
            GameProcessor.Inst.EventCenter.Raise(new SystemUseEvent()
            {
                Type = ItemType.Material,
                ItemId = ItemHelper.Seal_Ticket,
                Quantity = 1
            });

            GameProcessor.Inst.EventCenter.Raise(new ChangePageEvent() { Page = ViewPageType.View_Battle });

            GameProcessor.Inst.EventCenter.Raise(new ChangeMainMapEvent() { Type = RuleType.Seal, MapId = type });
        }
    }


    public void OnClick_Close()
    {
        this.gameObject.SetActive(false);
    }
}
