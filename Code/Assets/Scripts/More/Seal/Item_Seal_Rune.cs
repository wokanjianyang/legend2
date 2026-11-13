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


        //    txt += "£¨Ã¿" + lpLevel + "¼¶+" + StringHelper.FormatAttrValueText(atrId, atrVue * level) + "£©";


        //    this.Txt_Name.text = StringHelper.FormatAttrValueName(atrId);
        //}

        public void SetContent(SealConfig config, int currentLevel)
        {

        }
    }
}
