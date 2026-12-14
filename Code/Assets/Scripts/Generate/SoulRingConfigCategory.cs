using System;
using System.Collections.Generic;
using System.Linq;

namespace Game
{

    public partial class SoulRingConfigCategory
    {

    }

    public partial class SoulRingConfig
    {
        public Dictionary<int, double> GetTotalAtrList(int level, int percent)
        {
            Dictionary<int, double> dict = new Dictionary<int, double>();

            for (int i = 0; i < AtrIdList.Length; i++)
            {
                int rl = RequireList[i];

                if (level > rl)
                {
                    int riseLevel = level - rl;
                    int attrId = AtrIdList[i];
                    double attrValue = AtrVueList[i] * riseLevel;
                    attrValue = attrValue * (100 + percent) / 100;
                    dict[attrId] = attrValue;
                }
            }

            for (int i = 0; i < SpeIdList.Length; i++)
            {
                if (level >= SpeRequireList[i])
                {
                    dict[SpeIdList[i]] = SpeVueList[i];
                }
            }

            return dict;
        }
    }

    public partial class SoulBoneConfig
    {
        public Dictionary<int, double> GetTotalAtrList(int level, int percent)
        {
            Dictionary<int, double> dict = new Dictionary<int, double>();

            for (int i = 0; i < AtrIdList.Length; i++)
            {
                int rl = RequireList[i];

                if (level > rl)
                {
                    int riseLevel = level - rl;
                    int attrId = AtrIdList[i];
                    double attrValue = AtrVueList[i] * riseLevel;
                    attrValue = attrValue * (100 + percent) / 100;
                    dict[attrId] = attrValue;
                }
            }

            for (int i = 0; i < LpAtrIdList.Length; i++)
            {
                int lv = level / LpAtrVueRequire[i];
                if (lv > 0)
                {
                    dict[LpAtrIdList[i]] = LpAtrVueList[i] * lv;
                }
            }

            return dict;
        }
    }
}
