using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Game;
using Game.Data;
using UnityEngine;
using UnityEngine.UI;

public class Dialog_Seal_Detail : MonoBehaviour
{

    public Button Btn_Close;

    public Text Txt_Name;
    public Text Txt_Level;

    public Transform tf_attr;
    private List<Forge_Atr_Item> AtrList;

    public Transform tf_spe;
    private List<Item_Atr_Loop> AtrLoopList;

    public Transform tf_rune;
    private List<Item_Seal_Rune> SealRuneList;

    private int Sid = 0;

    private void Awake()
    {
        Btn_Close.onClick.AddListener(OnClick_Close);

        AtrList = tf_attr.GetComponentsInChildren<Forge_Atr_Item>(true).ToList();
        AtrLoopList = tf_spe.GetComponentsInChildren<Item_Atr_Loop>(true).ToList();
        SealRuneList = tf_rune.GetComponentsInChildren<Item_Seal_Rune>(true).ToList();
    }

    public void Open(int sid)
    {
        this.gameObject.SetActive(true);

        this.Sid = sid;
        this.Show();
    }

    private void Show()
    {
        SealConfig config = SealConfigCategory.Instance.Get(this.Sid);

        User user = User_Data_Manager.Data;

        int level = user.GetSealLevel(this.Sid);
        level = Math.Min(level, config.MaxLevel);

        this.Txt_Name.text = config.Name;
        this.Txt_Level.text = string.Format("µÈ¼¶£ºLv.{0}£¨Max{1}£©", level, config.MaxLevel);

        for (int i = 0; i < AtrList.Count; i++)
        {
            Forge_Atr_Item attrItem = AtrList[i];

            if (i >= config.AtrIdList.Length)
            {
                attrItem.gameObject.SetActive(false);
            }
            else
            {
                attrItem.gameObject.SetActive(true);

                double atrVue = config.AtrVueList[i];

                attrItem.SetContent(config.AtrIdList[i], atrVue * level, atrVue);
            }
        }

        AtrLoopList[0].SetContent(config.LpAtrId, config.LpAtrVue, config.LpAtrVueRequire, level);

        if (config.RuneId > 0)
        {
            SealRuneList[0].gameObject.SetActive(true);
            SealRuneList[0].SetContent(config, level);
        }
        else
        {
            SealRuneList[0].gameObject.SetActive(false);
        }

    }

    public void OnClick_Close()
    {
        this.gameObject.SetActive(false);
    }
}
