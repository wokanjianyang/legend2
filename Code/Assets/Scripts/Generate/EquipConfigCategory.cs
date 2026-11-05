using Game.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game
{

    public partial class EquipConfigCategory
    {
        private int[] rates = { 1, 5, 40, 200, 1000 };
        private int[] rates1 = { 1, 3, 15, 120, 600, 3000 };
        private int[] rates2 = { 1, 5, 15, 120, 600, 3000, 10000 };

        public Item BuildEquip(int configId, double qualityRise, int seed, int layer)
        {
            EquipConfig config = this.Get(configId);

            if (config.Cycle == 1)
            {
                return BuildCycle1(config, qualityRise, seed);
            }
            if (config.Cycle >= 2 && config.Cycle <= 9)
            {
                Item item = BuildCycle1(config, qualityRise, seed);
                item.Layer = layer;

                return item;
            }
            else if (config.Cycle == 10)
            {
                return BuildCycle10(config, seed);
            }

            return null;
        }

        public int RandomQuality(int cycle, double qualityRise)
        {
            if (cycle == 1)
            {
                return MathHelper.RandomArrayIndex(rates, qualityRise);
            }
            else if (cycle == 2)
            {
                return MathHelper.RandomArrayIndex(rates1, qualityRise);
            }
            else if (cycle == 3)
            {
                return MathHelper.RandomArrayIndex(rates2, qualityRise);
            }

            return 1;
        }

        public Equip BuildCycle1(EquipConfig config, double qualityRise, int seed)
        {
            int quality = RandomQuality(config.Cycle, qualityRise);

            int runeId = 0;
            int suitId = 0;

            if (quality >= 3)
            {
                SkillRuneConfig runeConfig = SkillRuneConfigCategory.Instance.RandomEquipRuneId(quality, config.Role, config.Cycle, config.LevelRequired);

                if (runeConfig == null)
                {

                    Debug.LogError("erro config equip id£º" + config.Id);
                }

                runeId = runeConfig.Id;

                if (quality >= 4)
                {
                    suitId = SkillSuitConfigCategory.Instance.RandomSuit(runeConfig.SkillId, config.Cycle, quality, seed).Id;
                }
            }

            Equip item = new Equip(config.Id, runeId, suitId, quality);
            item.Init(seed);

            return item;
        }

        public Equip BuildCycle10(EquipConfig config, int seed)
        {
            Equip item = new Equip(config.Id, 0, 0, config.Quality);

            int lgId = item.Config.LegendId;
            int lgFlair = RandonFlair(seed);

            item.LegendData = new KeyValuePair<int, int>(lgId, lgFlair);

            return item;
        }

        public Equip BuildCycle10(int configId, int lgId, int lgFlair)
        {
            Equip item = new Equip(configId, 0, 0, 7);

            item.LegendData = new KeyValuePair<int, int>(lgId, lgFlair);

            return item;
        }


        private int RandonFlair(int seed)
        {
            if (seed > 0)
            {
                return 40;
            }

            return RandomHelper.RandomSerialNumber(20, 100);

        }

        public Item BuildOfflineEquip(int configId, int quality)
        {
            EquipConfig config = this.Get(configId);

            int runeId = 0;
            int suitId = 0;

            SkillRuneConfig runeConfig = SkillRuneConfigCategory.Instance.RandomEquipRuneId(quality, config.Role, config.Cycle, config.LevelRequired);

            runeId = runeConfig.Id;

            suitId = SkillSuitConfigCategory.Instance.RandomSuit(runeConfig.SkillId, config.Cycle, quality, 0).Id;

            Equip item = new Equip(configId, runeId, suitId, quality);
            item.Init(0);

            return item;
        }

        public Equip BuildByPack(int configId)
        {
            GiftPackEquipConfig config = GiftPackEquipConfigCategory.Instance.Get(configId);

            Equip item = new Equip(config.EquipId, config.RuneId, config.SuitId, config.Quality);
            item.Layer = config.Layer;

            List<KeyValuePair<int, long>> AttrEntryList = new List<KeyValuePair<int, long>>();

            for (int i = 0; i < config.AttrIdList.Length; i++)
            {
                int attrId = config.AttrIdList[i];
                AttrEntryConfig entryConfig = AttrEntryConfigCategory.Instance.GetConfig(config.Cycle, attrId, item.Config.LevelRequired);
                AttrEntryList.Add(new KeyValuePair<int, long>(attrId, entryConfig.MaxValue));
            }

            item.AttrEntryList = AttrEntryList;

            return item;
        }


        public int GetOfflineKeepCount(int count)
        {
            return count / rates[rates.Length - 1];
        }

        public int GetOfflineKeepCount1(int count)
        {
            return count / rates[rates.Length - 2];
        }
    }
}