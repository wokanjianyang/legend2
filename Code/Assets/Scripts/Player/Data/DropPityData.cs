using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Data
{

    public class DropPityData
    {
        public Dictionary<int, DropPityItem> dict = new Dictionary<int, DropPityItem>();

        public DropPityItem GetPity(int key, int rate)
        {
            if (!dict.ContainsKey(key))
            {
                DropPityItem item = new DropPityItem(key, rate);

                dict[key] = item;
            }

            if (dict[key].Rate != rate)
            {
                dict[key].Rate = rate;
            }

            return dict[key];
        }

        public static int Type_Seal = 1; //铭文金色保底Key
        public static int Type_Seal_Rate = 20; //铭文金色保底概率
    }

    public class DropPityItem
    {
        public DropPityItem(int id, int rate)
        {
            this.Id = id;
            this.Rate = rate;
        }

        public int Id = 0;

        //概率，1/100
        public int Rate = 0;

        //已出货数量
        public int Number = 0;

        //累计次数
        public int Total = 0;

        public bool Run()
        {
            this.Total++;

            bool ret = false;

            if ((Number * 1.2) < (Total / Rate))
            { //出货率低于预期水平，则必定出货
                ret = true;
            }
            else if ((Number * 0.9) > (Total / Rate))
            { //出货率高于预期水平，则必定不出货
                ret = false;
            }
            else
            {  //正常水平，则随机出货
                ret = RandomHelper.RandomDropRate(Rate);
            }

            if (ret)
            { //如果出货了,则记录+1
                this.Number++;
            }

            return ret;
        }
    }
}
