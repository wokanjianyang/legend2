using Game.Data;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game
{
    public class Item_Seal : MonoBehaviour, IPointerClickHandler
    {
        public Image Img_Logo;
        public Text Txt_Name;
        public Text Txt_Level;

        public SealConfig Config { get; set; }

        // Start is called before the first frame update
        void Awake()
        {

        }

        // Update is called once per frame
        void OnEnable()
        {
            if (Config != null)
            {
                this.Show();
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            //Debug.Log("click card item");

            Dialog_Seal panel = this.GetComponentInParent<Dialog_Seal>();
            panel.ShowDetail(Config.Id);
        }

        public void Show()
        {
            User user = User_Data_Manager.Data;

            int level = user.GetSealLevel(Config.Id);

            this.Txt_Level.text = string.Format("Lv.{0}£¨Max{1}£©", level, Config.MaxLevel);
        }

        public void SetContent(SealConfig config)
        {
            this.Config = config;
            this.Txt_Name.text = string.Format("<color=#{0}>{1}</color>", QualityConfigHelper.GetQualityColor(Config.Quality), config.Name);

            if (config.SkillId > 0)
            {
                this.Img_Logo.sprite = PrefabHelper.Instance().GetSkillLog(config.SkillId);
            }
            else
            {
                this.Img_Logo.sprite = PrefabHelper.Instance().GetItemLogo(config.Logo);
            }


            this.Show();
        }
    }
}
