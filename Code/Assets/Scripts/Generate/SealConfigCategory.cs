using Game.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game
{

    public partial class SealConfigCategory
    {
        public Dictionary<int, int> Build(int progress, DropPityItem pity)
        {
            Dictionary<int, int> drops = new Dictionary<int, int>();

            int count = (progress - 1) / 10 + 5;

            //判断金色保底
            bool ret = pity.Run();
            if (ret)  //生成珍贵道具 
            {
                count--;

                List<SealConfig> configs = this.list.Where(m => m.DropType == 1 && m.StartLevel <= progress && progress <= m.EndLevel).ToList();
                int[] rates = configs.Select(m => m.DropRate).ToArray();

                int index = MathHelper.PickIndex(rates);
                int dropId = configs[index].Id;

                if (!drops.ContainsKey(dropId))
                {
                    drops[dropId] = 0;
                }
                drops[dropId]++;

            }

            for (int i = 0; i < count; i++)
            {
                List<SealConfig> configs = this.list.Where(m => m.DropType != 1 && m.StartLevel <= progress && progress <= m.EndLevel).ToList();
                int[] rates = configs.Select(m => m.DropRate).ToArray();

                int index = MathHelper.PickIndex(rates);
                int dropId = configs[index].Id;

                if (!drops.ContainsKey(dropId))
                {
                    drops[dropId] = 0;
                }
                drops[dropId]++;
            }

            return drops;
        }


    }

    public partial class SealConfig
    {
        public List<KeyValuePair<int, double>> GetTotalAtrList(long level)
        {
            List<KeyValuePair<int, double>> list = new List<KeyValuePair<int, double>>();

            level = Math.Min(level, this.MaxLevel);

            if (level > 0)
            {
                //普通属性
                for (int i = 0; i < AtrIdList.Length; i++)
                {
                    list.Add(new KeyValuePair<int, double>(AtrIdList[i], AtrVueList[i] * level));
                }

                //特殊属性
                long lpLevel = level / LpAtrVueRequire;

                list.Add(new KeyValuePair<int, double>(LpAtrId, LpAtrVue * lpLevel));
            }

            return list;
        }
    }
}