using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game
{
    public class Item_Atr_Loop : MonoBehaviour
    {
        [LabelText("Txt_Name")]
        public Text Txt_Name;

        [LabelText("Txt_Attr")]
        public Text Txt_Attr;

        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        public void SetContent(int atrId, double atrVue, long lpLevel, long currentLevel)
        {
            string txt = " + " + StringHelper.FormatAttrValueText(atrId, atrVue);

            long level = currentLevel / lpLevel;


            txt += "£¨Ã¿" + lpLevel + "¼¶+" + StringHelper.FormatAttrValueText(atrId, atrVue * level) + "£©";


            this.Txt_Name.text = StringHelper.FormatAttrValueName(atrId);
            this.Txt_Attr.text = txt;
        }

        public void SetSeal(SealConfig config, int currentLevel)
        {

        }
    }
}
