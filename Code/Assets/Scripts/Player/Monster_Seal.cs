using Game;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;

public class Monster_Seal : APlayer
{
    private int Progress = 0;
    MonsterSealConfig Config;

    public Monster_Seal(int mapId, int quality)
    {
        this.GroupId = 2;
        this.RuleType = RuleType.Seal;
        this.Progress = mapId;
        this.Quality = quality;

        Config = MonsterSealConfigCategory.Instance.GetAll().Select(m => m.Value).Where(m => m.StartLevel <= mapId && mapId <= m.EndLevel).FirstOrDefault();

        this.Init();
        this.EventCenter.AddListener<DeadRewarddEvent>(MakeReward);
    }

    private void Init()
    {
        this.Camp = PlayerType.Enemy;
        this.Name = "铭文守卫";
        this.Level = 50 + this.Progress;

        this.FashionId = (this.Progress - 1) % 72 + 1;

        this.SetAttr();  //设置属性值
        this.SetSkill(); //设置技能

        base.Load();
        this.Logic.SetData(null); //设置UI
    }

    private void SetSkill()
    {
        //加载技能
        List<SkillData> list = new List<SkillData>();

        list.Add(new SkillData(9001, (int)SkillPosition.Default)); //增加默认技能

        foreach (SkillData skillData in list)
        {
            List<SkillRune> runeList = SkillRuneConfigCategory.Instance.GetAllRune(skillData.SkillId, 99);
            List<SkillSuit> suitList = SkillSuitConfigCategory.Instance.GetAllSuit(skillData.SkillId, 99);
            List<SkillTalent> talentList = SkillTalentConfigCategory.Instance.GetAllTalent(skillData.SkillId, 99);

            SkillPanel skillPanel = new SkillPanel(skillData, runeList, suitList, talentList, false);

            SkillState skill = new SkillState(this, skillPanel, skillData.Position, 0);
            SelectSkillList.Add(skill);
        }
    }

    private double[] HpTypeList = new double[] { 1, 2, 3, 5 };
    private double[] AtkTypeList = new double[] { 1, 1.2, 1.5, 2 };
    private double[] DefTypeList = new double[] { 1, 2, 3, 5 };

    private void SetAttr()
    {
        int riseLevel = Progress - Config.StartLevel;

        double hpRise = Math.Pow(Config.RiseHp, riseLevel);
        double defRise = Math.Pow(Config.RiseDef, riseLevel);
        double atkRise = Math.Pow(Config.RiseAtk, riseLevel);

        double hp = StringHelper.StringToNumber(Config.Hp) * HpTypeList[Quality - 1];
        double atk = StringHelper.StringToNumber(Config.Atk) * AtkTypeList[Quality - 1];
        double def = StringHelper.StringToNumber(Config.Def) * DefTypeList[Quality - 1];

        long missRise = (long)(Config.RiseMiss * riseLevel);
        long accuracyRise = (long)(Config.Accuracy * riseLevel);
        long diRise = (long)(Config.DiRise * riseLevel);
        long drRise = (long)(Config.DrRise * riseLevel);
        long crRise = (long)(Config.CrRise * riseLevel);
        long crdRise = (long)(Config.CrdRise * riseLevel);
        long mulDrRise = (long)(Config.MulDrRise * riseLevel);
        //long mulDrRise = 

        //if (Progress >= 100)
        //{
        //    Debug.Log("hp:" + hp);
        //    Debug.Log("attr:" + attr);
        //    Debug.Log("def:" + def);
        //}
        //Debug.Log("Defend " + this.Progress + " HP:" + StringHelper.FormatNumber(hp));

        AttributeBonus.SetAttr(AttributeEnum.HP, AttributeFrom.ConfigBase, hp * hpRise);
        AttributeBonus.SetAttr(AttributeEnum.PhyAtk, AttributeFrom.ConfigBase, atk * atkRise);
        AttributeBonus.SetAttr(AttributeEnum.MagicAtk, AttributeFrom.ConfigBase, atk * atkRise);
        AttributeBonus.SetAttr(AttributeEnum.SpiritAtk, AttributeFrom.ConfigBase, atk * atkRise);
        AttributeBonus.SetAttr(AttributeEnum.Def, AttributeFrom.ConfigBase, def * defRise);

        AttributeBonus.SetAttr(AttributeEnum.DamageIncrea, AttributeFrom.ConfigBase, Config.DamageIncrea + diRise);
        AttributeBonus.SetAttr(AttributeEnum.DamageResist, AttributeFrom.ConfigBase, Config.DamageResist + drRise);
        AttributeBonus.SetAttr(AttributeEnum.CritRate, AttributeFrom.ConfigBase, Config.CritRate + crRise);
        AttributeBonus.SetAttr(AttributeEnum.CritDamage, AttributeFrom.ConfigBase, Config.CritDamage + crdRise);

        AttributeBonus.SetAttr(AttributeEnum.Lucky, AttributeFrom.ConfigBase, Config.Lucky);
        AttributeBonus.SetAttr(AttributeEnum.Curse, AttributeFrom.ConfigBase, Config.Curse);
        AttributeBonus.SetAttr(AttributeEnum.Accuracy, AttributeFrom.ConfigBase, Config.Accuracy + accuracyRise);
        AttributeBonus.SetAttr(AttributeEnum.Miss, AttributeFrom.ConfigBase, Config.Miss + missRise);

        AttributeBonus.SetAttr(AttributeEnum.MulDamageResist, AttributeFrom.ConfigBase, Config.MulDamageResist + mulDrRise);


        this.SetSpeed(Config.Speed, Config.Speed);

        //回满当前血量
        SetHP(AttributeBonus.CalBattleTotalAttr(AttributeEnum.HP));

        //回满当前血量
        SetHP(AttributeBonus.CalBattleTotalAttr(AttributeEnum.HP));
    }

    public override float DoEvent()
    {
        return base.DoEvent();
    }

    private void MakeReward(DeadRewarddEvent dead)
    {
        BuildReword(false);

        double rs = User_Data_Manager.Data.AttributeBonus.CalPanelTotalAttr(AttributeEnum.BurstMul);
        int bm = MathHelper.RandomBurstMul(rs);

        for (int i = 0; i < bm; i++)
        {
            BuildReword(true);
        }
    }

    private void BuildReword(bool isBurstMul)
    {
        User user = User_Data_Manager.Data;

        //增加宠物经验，神器经验
        double kc = (this.Progress * this.Quality * 10) / ConfigHelper.PetKillPercent;
        int wc = this.Progress / 5 + 1;

        user.KillMonsterEnvent(kc, this.Quality, wc);
        user.SaveTaskProgress(this.Progress * this.Quality);

        double expRise = (user.AttributeBonus.CalPanelTotalAttr(AttributeEnum.ExpIncrea) + 100) / 100.0;
        double goldRise = (user.AttributeBonus.CalPanelTotalAttr(AttributeEnum.GoldIncrea) + 100) / 100.0;

        double bg = Config.Gold + (this.Progress - Config.StartLevel) * Config.GoldRise;

        long exp = (long)(bg * this.Quality * expRise);
        long gold = (long)(bg * this.Quality * goldRise);

        bool showMessage = 1 >= AppHelper.SetData.InfoColor;
        if (showMessage)
        {
            GameProcessor.Inst.EventCenter.Raise(new BattleMsgEvent()
            {
                Type = RuleType,
                Message = BattleMsgHelper.BuildMonsterDeadMessage(this, exp, gold, null, isBurstMul, kc)
            });
        }

        //增加经验,金币
        user.AddExpAndGold(exp, gold);
    }
}
