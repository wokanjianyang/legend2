using Game.Data;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game
{
    public class SkillData
    {
        public int SkillId { get; set; }
        public MagicData MagicExp { get; set; } = new MagicData();
        public MagicData MagicLevel { get; set; } = new MagicData();

        //技能状态
        public SkillStatus Status { get; set; }

        //装配位置
        public int Position { get; set; }

        //public bool Recovery { get; set; } = false;

        [JsonIgnore]
        public SkillConfig SkillConfig { get; set; }

        public long GetLevelUpExp()
        {
            long rate = (MagicLevel.Data - 1) / 10 + 1;

            return rate * MagicLevel.Data * SkillConfig.Exp;
        }

        public SkillData(int skillId, int position)
        {
            this.Position = position;
            SkillConfig = SkillConfigCategory.Instance.Get(skillId);
            this.SkillId = SkillConfig.SkillId;
        }

        public void AddExp(long exp)
        {
            User user = User_Data_Manager.Data;

            this.MagicExp.Data += exp;
            while (this.MagicExp.Data >= GetLevelUpExp() && !this.IsFull())
            {
                var upExp = GetLevelUpExp();
                this.MagicLevel.Data++;
                this.MagicExp.Data -= upExp;
            }
        }

        public bool IsFull()
        {
            User user = User_Data_Manager.Data;
            int limit = (int)user.AttributeBonus.CalPanelAtr(AttributeEnum.SkillLimit) + 10;

            if (this.MagicLevel.Data < limit)
            {
                return false;
            }

            if (this.MagicExp.Data < GetLevelUpExp())
            {
                return false;
            }

            return true;
        }
        //----------------
    }

    public enum SkillType
    {
        Passive = 1,//被动技能
        Single_Attack = 2,  //单体攻击技能
        Mutil_Attack = 3, //范围攻击技能
        Valet = 4, //召唤技能
        Map = 5,  //场景技能（比如火墙）
        Shield = 6,//护盾技能
        Expert = 7,//专精技能
        Restore = 8, //恢复技能
        Row_Attack = 9, //直线攻击
    }

    public enum SkillStatus
    {
        /// <summary>
        /// 未学习
        /// </summary>
        Normal = 0,
        /// <summary>
        /// 已学习
        /// </summary>
        Learn = 1,
        /// <summary>
        /// 已装配
        /// </summary>
        Equip = 2,
    }

    public enum SkillPosition
    {
        Default = 999999
    }
}
