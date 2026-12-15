namespace Game
{
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;

    public class RecoverySetting
    {
        public int SetTotal { get; set; } = 0;

        //普通装备
        public int EquipQualityKeep { get; set; } = 0;
        public int GoldTotal { get; set; } = 0;

        public int ExpTotal { get; set; } = 0;

        public int LuckyTotal { get; set; } = 0;

        public int CurseTotal { get; set; } = 0;

        public int SpeedTotal { get; set; } = 0;

        public int CdTotal { get; set; } = 0;

        public int DropRate { get; set; } = 0;

        public int DropQuality { get; set; } = 0;

        public int EquipQualityRecovery { get; set; } = 0;

        public int EquipLevel { get; set; } = 0;

        public int SkLevel { get; set; } = 0;

        public int MulTotal { get; set; } = 0;

        public int Crit { get; set; } = 0;

        public int Skl { get; set; } = 0;

        public Dictionary<int, bool> EquipRole { get; private set; } = new Dictionary<int, bool>();

        public Dictionary<int, bool> SkillDict { get; private set; } = new Dictionary<int, bool>();

        //图鉴
        public int CardEquipLevel { get; set; } = 0;

        public int CardPetLevel { get; set; } = 0;

        public int CardPetQuality { get; set; } = 0;

        //传奇装备
        public int LegendLevel { get; set; } = 0;

        public int LegendKeep { get; set; } = 0;

        //其他回收
        public int SpecailLevel { get; set; } = 0;

        public int PetQuality { get; set; } = 0;

        private int KeepStartQuality = 3;


        public RecoverySetting()
        {

        }

        public bool CheckRecovery(Item item, RecoveryType type)
        {
            if (item.IsLock)
            {
                return false;
            }

            if (item.GetItemType() == ItemType.Equip)
            {
                Equip equip = item as Equip;

                if (equip.RefineLevel.Data > 0)
                {
                    return false;
                }

                int role = equip.Config.Role;
                int cycle = equip.Config.Cycle;
                int level = equip.GetRequired();
                int quality = equip.GetQuality();
                long ar = equip.GetAttrRateCount();
                bool keepSkill = false;
                if (equip.SkillSuitConfig != null)
                {
                    //keepSkill = User_Data_Manager.Data.CheckKeepSkill(equip.SkillRuneConfig.SkillId, equip.SkillRuneConfig.SkillLayer);
                }


                if (cycle >= 1 && cycle < 10)
                {
                    //普通回收

                    //先判断保留
                    if (EquipQualityKeep > 0 && quality >= EquipQualityKeep + KeepStartQuality)
                    {
                        if (GoldTotal > 0)
                        {
                            long gt = equip.AttrEntryList.Where(m => m.Key == (int)AttributeEnum.GoldIncrea).Select(m => m.Value).Sum();
                            if (gt >= GoldTotal)
                            {
                                item.IsKeep = true;
                                return false;
                            }
                        }

                        if (ExpTotal > 0)
                        {
                            long et = equip.AttrEntryList.Where(m => m.Key == (int)AttributeEnum.ExpIncrea).Select(m => m.Value).Sum();
                            if (et >= ExpTotal)
                            {
                                item.IsKeep = true;
                                return false;
                            }
                        }

                        if (LuckyTotal > 0)
                        {
                            long lucky = equip.AttrEntryList.Where(m => m.Key == (int)AttributeEnum.Lucky).Select(m => m.Value).Sum();
                            if (lucky >= LuckyTotal)
                            {
                                item.IsKeep = true;
                                return false;
                            }
                        }

                        if (CurseTotal > 0)
                        {
                            long curse = equip.AttrEntryList.Where(m => m.Key == (int)AttributeEnum.Curse).Select(m => m.Value).Sum();
                            if (curse >= CurseTotal)
                            {
                                item.IsKeep = true;
                                return false;
                            }
                        }

                        if (SpeedTotal > 0)
                        {
                            long speed = equip.AttrEntryList.Where(m => m.Key == (int)AttributeEnum.Speed).Select(m => m.Value).Sum();
                            if (speed >= SpeedTotal)
                            {
                                item.IsKeep = true;
                                return false;
                            }
                        }

                        if (CdTotal > 0)
                        {
                            long cd = equip.AttrEntryList.Where(m => m.Key == (int)AttributeEnum.Cd).Select(m => m.Value).Sum();
                            if (cd >= CdTotal)
                            {
                                item.IsKeep = true;
                                return false;
                            }
                        }
                        if (DropRate > 0)
                        {
                            long rateTotal = equip.AttrEntryList.Where(m => m.Key == (int)AttributeEnum.BurstIncrea).Select(m => m.Value).Sum();
                            if (rateTotal >= DropRate)
                            {
                                item.IsKeep = true;
                                return false;
                            }
                        }

                        if (DropQuality > 0)
                        {
                            long qualityTotal = equip.AttrEntryList.Where(m => m.Key == (int)AttributeEnum.QualityIncrea).Select(m => m.Value).Sum();
                            if (qualityTotal >= DropQuality)
                            {
                                item.IsKeep = true;
                                return false;
                            }
                        }

                        if (SkLevel > 0)
                        {
                            long skTotal = equip.AttrEntryList.Where(m => m.Key == (int)AttributeEnum.SkillLevelRise).Select(m => m.Value).Sum();
                            if (skTotal >= SkLevel)
                            {
                                item.IsKeep = true;
                                return false;
                            }
                        }

                        if (MulTotal > 0)
                        {
                            long mulTotal = equip.AttrEntryList.Where(m => m.Key == (int)AttributeEnum.MulHp).Select(m => m.Value).Sum();
                            if (mulTotal >= MulTotal)
                            {
                                item.IsKeep = true;
                                return false;
                            }

                            mulTotal = equip.AttrEntryList.Where(m => m.Key == (int)AttributeEnum.MulAtk).Select(m => m.Value).Sum();
                            if (mulTotal >= MulTotal)
                            {
                                item.IsKeep = true;
                                return false;
                            }

                            mulTotal = equip.AttrEntryList.Where(m => m.Key == (int)AttributeEnum.MulDef).Select(m => m.Value).Sum();
                            if (mulTotal >= MulTotal)
                            {
                                item.IsKeep = true;
                                return false;
                            }

                            mulTotal = equip.AttrEntryList.Where(m => m.Key == (int)AttributeEnum.MulDamageResist).Select(m => m.Value).Sum();
                            if (mulTotal >= MulTotal)
                            {
                                item.IsKeep = true;
                                return false;
                            }

                            mulTotal = equip.AttrEntryList.Where(m => m.Key == (int)AttributeEnum.MulDamageIncrea).Select(m => m.Value).Sum();
                            if (mulTotal >= MulTotal)
                            {
                                item.IsKeep = true;
                                return false;
                            }
                        }

                        if (Crit > 0)
                        {
                            long critTotal = equip.AttrEntryList.Where(m => m.Key == (int)AttributeEnum.CritRate).Select(m => m.Value).Sum();
                            if (critTotal >= Crit)
                            {
                                item.IsKeep = true;
                                return false;
                            }
                        }

                        if (Skl > 0)
                        {
                            foreach (var sp in equip.AttrEntryList)
                            {
                                if (sp.Key >= 21001 && sp.Key <= 23099 && sp.Value >= Skl)
                                {
                                    int skillId = sp.Key - 20000;
                                    if (SkillDict.ContainsKey(skillId) && SkillDict[skillId])
                                    {
                                        item.IsKeep = true;
                                        return false;
                                    }
                                }
                            }
                        }

                        if (equip.SkillSuitConfig != null)
                        {
                            if (item.GetRequired() >= EquipLevel && keepSkill)
                            {
                                item.IsKeep = true;
                                return false;
                            }
                        }

                    }

                    if (equip.LegendData.Key > 0)
                    {
                        return false;
                    }

                    if (equip.GetRequired() < EquipLevel || EquipRole.GetValueOrDefault(role, false) || quality <= EquipQualityRecovery)
                    {
                        return true;
                    }
                }
                else if (cycle == 10)
                {
                    if (LegendKeep > 0 && equip.LegendData.Value >= LegendKeep)
                    {
                        return false;
                    }

                    if (LegendLevel > 0 && equip.GetRequired() < LegendLevel)
                    {
                        return true;
                    }
                }
            }
            else if (item.GetItemType() == ItemType.EquipSpeical)
            {
                //四格回收
                if (item.Layer < SpecailLevel)
                {
                    return true;
                }
            }
            else if (item.GetItemType() == ItemType.Pet)
            {
                Pet pet = item as Pet;
                if (item.GetQuality() <= PetQuality && pet.KillCount.Data <= 0)
                {
                    return true;
                }
            }

            return false;
        }

        public bool CheckAutuCard(Item item)
        {

            if (item.IsLock)
            {
                return false;
            }

            User user = User_Data_Manager.Data;

            if (item.GetItemType() == ItemType.Equip)
            {
                Equip equip = item as Equip;

                if (equip.Config.Cycle >= 10 || equip.RefineLevel.Data > 0 || equip.GetRequired() > this.CardEquipLevel || equip.LegendData.Key > 0)
                {
                    return false;
                }

                int cycle = equip.Config.Cycle;

                if (cycle <= 9)
                {
                    //普通回收

                    if (equip.GetCardId() > 0 && equip.GetQuality() == equip.Config.CardQuality && !user.IsCardMax(equip.GetCardId()))
                    {
                        return true;
                    }
                }
            }
            else if (item.GetItemType() == ItemType.Pet)
            {
                Pet pet = item as Pet;
                if (this.CardPetLevel <= 0 || this.CardPetQuality <= 0)
                {
                    return false;
                }

                int cardId = pet.GetCardId();

                if (pet.Config.Id <= this.CardPetLevel && pet.GetQuality() <= (this.CardPetQuality + 4) && cardId > 0 && !user.IsCardMax(cardId))
                {
                    return true;
                }
            }

            return false;
        }

        public bool isSkillRecovery(int skillId)
        {
            if (!SkillDict.ContainsKey(skillId))
            {
                return false;
            }

            return SkillDict[skillId];
        }
    }

    public enum RecoveryType
    {
        Drop = 1,//打怪掉落
        Other = 2, //其他
    }
}
