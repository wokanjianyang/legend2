using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Game;
using UnityEngine;
using UnityEngine.UI;

public class Dialog_Seal : MonoBehaviour, IBattleLife
{
    public Button Btn_Close;

    private int SelectStage = 0;
    public Transform Tf_Nav;
    private List<Toggle> toggleStageList = new List<Toggle>();

    public ScrollRect sr_Boss;
    private List<Item_Seal> items = new List<Item_Seal>();

    public Dialog_Seal_Detail Dlg_Seal_Detail;

    public int Order => (int)ComponentOrder.Dialog;

    // Start is called before the first frame update
    void Start()
    {
        toggleStageList = Tf_Nav.GetComponentsInChildren<Toggle>().ToList();

        this.Btn_Close.onClick.AddListener(OnClick_Close);

        for (int i = 0; i < toggleStageList.Count; i++)
        {
            int index = i;
            toggleStageList[i].onValueChanged.AddListener((isOn) =>
            {
                this.ChangePanel(index);
            });
        }

        this.Init();
        this.ChangePanel(0);
    }

    public void OnBattleStart()
    {
        GameProcessor.Inst.EventCenter.AddListener<OpenDialogEvent>(this.Open);
    }

    private void Open(OpenDialogEvent e)
    {
        if (e.Type == DialogType.Seal)
        {
            this.gameObject.SetActive(true);
        }
    }

    private void Init()
    {
        GameObject ItemPrefab = Resources.Load<GameObject>("Prefab/More/Seal/Item_Seal");

        List<SealConfig> configs = SealConfigCategory.Instance.GetAll().Select(m => m.Value).ToList();

        for (int i = 0; i < configs.Count; i++)
        {
            var item = GameObject.Instantiate(ItemPrefab);
            var com = item.GetComponentInChildren<Item_Seal>();

            com.SetContent(configs[i]);

            item.transform.SetParent(this.sr_Boss.content);
            item.transform.localScale = Vector3.one;
            item.gameObject.SetActive(false);

            items.Add(com);
        }
    }

    private void ChangePanel(int index)
    {
        this.SelectStage = index;
        this.Show();
    }

    public void ShowDetail(int sid)
    {
        this.Dlg_Seal_Detail.Open(sid);
    }

    public void OnClick_Close()
    {
        this.gameObject.SetActive(false);
    }

    private void Show()
    {
        foreach (var item in items)
        {
            if (item.Config.Type == SelectStage)
            {
                item.gameObject.SetActive(true);
            }
            else
            {
                item.gameObject.SetActive(false);
            }

        }
    }
}
