using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game
{
    public class Item_Seal_Rune : MonoBehaviour
    {
        public Text Txt_Name;


        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        //public void SetContent(int atrId, double atrVue, long lpLevel, long currentLevel)
        //{
        //    string txt = " + " + StringHelper.FormatAttrValueText(atrId, atrVue);

        //    long level = currentLevel / lpLevel;


        //    txt += "（每" + lpLevel + "级+" + StringHelper.FormatAttrValueText(atrId, atrVue * level) + "）";


        //    this.Txt_Name.text = StringHelper.FormatAttrValueName(atrId);
        //}

        public void SetContent(SealConfig config, int currentLevel)
        {
            SkillConfig skillConfig = SkillConfigCategory.Instance.Get(config.SkillId);
            string skn = skillConfig.Name + "";

            if (config.RuneType == 1)  //rune
            {
                SkillRuneConfig runeConfig = SkillRuneConfigCategory.Instance.Get(config.RuneId);

                this.Txt_Name.text = string.Format("技能词条 <color=#{0}>{1}</color>（每{2}级+1）", "76B0FF", skn + runeConfig.Name, config.RuneRequireLevel);
            }
            else if (config.RuneType == 2)  //suit
            {
                SkillSuitConfig suitConfig = SkillSuitConfigCategory.Instance.Get(config.RuneId);

                this.Txt_Name.text = string.Format("技能套装 <color=#{0}>{1}</color>（每{2}级+1）", "FF0000", skn + suitConfig.Name, config.RuneRequireLevel);
            }
            else if (config.RuneType == 3)
            {  //talent
                SkillTalentConfig talentConfig = SkillTalentConfigCategory.Instance.Get(config.RuneId);

                this.Txt_Name.text = string.Format("技能天赋 <color=#{0}>{1}</color>（每{2}级+1）", "FFD700", skn + talentConfig.Name, config.RuneRequireLevel);
            }
        }
    }
}
