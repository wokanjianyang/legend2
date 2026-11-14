using Game;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Game.Data;

public class BattleRule_Seal : ABattleRule
{
    private bool Start = false;

    private int MapId = 0;

    private double MapTime = 0;

    private int MaxTime = 25;
    private int CurrentLayer = 1;
    private int[] LayerCount = new int[] { 40, 20, 10, 5 };

    protected override RuleType ruleType => RuleType.Seal;

    public BattleRule_Seal(Dictionary<string, object> param)
    {
        param.TryGetValue("MapId", out object mapId);

        this.MapId = (int)mapId;

        Start = true;
        MapTime = 0;
    }

    public override void DoMapLogic(int roundNum, double currentRoundTime)
    {
        if (!Start)
        {
            return;
        }
        //Debug.Log("create pill currentRoundTime:" + currentRoundTime);

        if (CurrentLayer <= LayerCount.Length)
        {
            MapTime += currentRoundTime;
        }

        string msg = "";
        if (CurrentLayer < 4)
        {
            msg = "下波出怪时间：" + (int)(MaxTime - MapTime);
        }
        else
        {
            msg = "击杀所有怪物通关";
        }
        GameProcessor.Inst.EventCenter.Raise(new ShowMainMapInfoEvent() { Message = msg });

        //Debug.Log("create pill MapTime:" + MapTime);
        var enemys = GameProcessor.Inst.PlayerManager.GetPlayersByCamp(PlayerType.Enemy);

        if (CurrentLayer <= LayerCount.Length && MapTime >= 1 && (MapTime >= MaxTime || enemys.Count <= 0))
        {
            for (int i = 0; i < LayerCount[CurrentLayer - 1]; i++)
            {
                var enemy = new Monster_Seal(MapId, CurrentLayer);
                GameProcessor.Inst.PlayerManager.LoadMonster(enemy);
            }

            CurrentLayer++;
            MapTime = 0;

            return;
        }

        if (CurrentLayer > LayerCount.Length && enemys.Count <= 0)
        {
            this.Start = false;

            //GameProcessor.Inst.EventCenter.Raise(new BattleMsgEvent() { Type = RuleType.Seal, Message = "挑战通关！" });

            BuildReward(MapId);

            GameProcessor.Inst.CloseBattle(RuleType.Seal, 14);
        }
    }

    private void BuildReward(int mapId)
    {
        User user = User_Data_Manager.Data;

        if (this.MapTime <= MaxTime * 4)
        {
            long progess = user.GetAchievementProgeress(AchievementProType.Seal);

            if (progess < mapId)
            {
                user.SetAchievementProgeress(AchievementProType.Seal, mapId);
            }
        }

        Dictionary<int, int> drops = SealConfigCategory.Instance.Build(this.MapId, user.DropPity.GetPity(DropPityData.Type_Seal, DropPityData.Type_Seal_Rate));

        foreach (var sp in drops)
        {
            user.SaveSealLevel(sp.Key, sp.Value);
        }

        GameProcessor.Inst.EventCenter.Raise(new BattleMsgEvent()
        {
            Type = RuleType.Normal,
            Message = buildMessage(drops)
        });

        //更新战力
        GameProcessor.Inst.UpdateInfo();
    }

    private string buildMessage(Dictionary<int, int> drops)
    {
        string message = "铭文之塔" + this.MapId + "层通关奖励：";

        foreach (var sp in drops)
        {
            SealConfig config = SealConfigCategory.Instance.Get(sp.Key);

            string qt = sp.Value > 1 ? "*" + sp.Value : "";
            message += $"<color=#{QualityConfigHelper.GetQualityColor(config.Quality)}>[{config.Name}]</color>" + qt;
        }

        return message;
    }

    public override void CheckGameResult()
    {

    }
}
