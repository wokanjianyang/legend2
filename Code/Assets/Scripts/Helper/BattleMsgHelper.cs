using System;
using System.Collections.Generic;
using System.Text;

namespace Game
{
    public class BattleMsgHelper
    {
        public static string BuildMonsterDeadMessage(APlayer monster, double exp, double gold, List<Item> Drops, bool burstMul, double killCount)
        {
            string drops = "";

            if (exp > 0)
            {
                drops += ",经验+" + StringHelper.FormatNumber(exp);
            }

            if (gold > 0)
            {
                drops += ",金币+" + StringHelper.FormatNumber(gold);
            }
            if (killCount > 0)
            {
                drops += ",杀敌+" + killCount;
            }

            if (Drops != null && Drops.Count > 0)
            {
                drops += ",掉落";
                foreach (var drop in Drops)
                {
                    string qt = "";
                    if (drop.Temp_Number > 1)
                    {
                        qt = "*" + drop.Temp_Number;
                    }

                    drops += $"<color=#{QualityConfigHelper.GetQualityColor(drop.GetQuality())}>[{drop.GetName()}]</color>" + qt;
                }
            }

            string deads = "";
            if (burstMul)
            {
                deads += "<color=#EE4444>鞭尸" + "</color>";
            }
            else
            {
                deads += "死亡";
            }

            string message = $"<color=#{QualityConfigHelper.GetQualityColor(monster.Quality)}>[{monster.Name}]</color><color=white>{deads}{drops}</color>";

            return message;
        }

        public static string BuildRewardMessage(string src, long exp, long gold, List<Item> Drops)
        {
            string drops = src + "";

            if (exp > 0)
            {
                drops += ",经验+" + StringHelper.FormatNumber(exp);
            }

            if (gold > 0)
            {
                drops += ",金币+" + StringHelper.FormatNumber(gold);
            }

            if (Drops != null && Drops.Count > 0)
            {
                drops += ",掉落";
                foreach (var drop in Drops)
                {
                    string qt = "";
                    if (drop.Temp_Number > 1)
                    {
                        qt = "*" + drop.Temp_Number + " ";
                    }

                    drops += $"<color=#{QualityConfigHelper.GetQualityColor(drop.GetQuality())}>[{drop.GetName()}]</color>" + qt;
                }
            }

            return drops;
        }

        public static string BuildAutoRecoveryMessage(int equipQuantity, List<Item> itemList, long gold)
        {
            string message = "回收" + equipQuantity + "件装备，获得";

            foreach (Item item in itemList)
            {
                message += item.Temp_Number + "个" + item.GetName() + "，";
            }

            if (gold > 0)
            {
                message += StringHelper.FormatNumber(gold) + "金币";
            }

            return message;
        }

        public static string BuildAutoCardMessage(List<Item> itemList)
        {
            string message = "自动提交图鉴：";

            foreach (Item item in itemList)
            {
                message += $"<color=#{QualityConfigHelper.GetQualityColor(item.GetQuality())}>[{item.GetName()}]</color>";
            }

            return message;
        }

        public static string BuildAutoWeaponessage(int wdId, long wdLevel, int feeId, long fee)
        {
            WeaponConfig config = WeaponConfigCategory.Instance.Get(wdId);

            string message = "神兵<color=#FFD700>" + config.Name + "</color>自动进阶到" + wdLevel + "级：";

            ItemConfig itemConfig = ItemConfigCategory.Instance.Get(feeId);

            message += $"消耗材料<color=#{QualityConfigHelper.GetQualityColor(itemConfig.Quality)}>[{itemConfig.Name}]</color>*{fee}";

            return message;
        }

        public static string BuildAchKillType(int id)
        {
            string message = "天降洪福，您击杀怪物获得一个神秘的彩蛋，自动激活成就：";

            AchievementConfig config = AchievementConfigCategory.Instance.Get(id);

            message += $"<color=#{QualityConfigHelper.GetQualityColor(5)}>[{config.Name}]</color>";


            return message;
        }

        public static string BuildGiftPackMessage(string src, double exp, double gold, List<Item> items)
        {
            string message = $"<color=#{QualityConfigHelper.GetQualityColor(4)}> {src}";
            if (exp > 0)
            {
                message += $"经验{StringHelper.FormatNumber(exp)}";
            }
            if (gold > 0)
            {
                message += $"金币{StringHelper.FormatNumber(gold)}";
            }

            if (items != null)
            {
                foreach (var item in items)
                {
                    message += $",{item.GetName()}*{item.Temp_Number}";
                }
            }

            return message + "</color>";
        }
    }
}