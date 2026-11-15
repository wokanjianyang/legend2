using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using ProtoBuf;

namespace Game
{
    [ProtoContract]
    [Config]
    public partial class MonsterSealConfigCategory : ProtoObject, IMerge
    {
        public static MonsterSealConfigCategory Instance;
		
        [ProtoIgnore]
        [BsonIgnore]
        private Dictionary<int, MonsterSealConfig> dict = new Dictionary<int, MonsterSealConfig>();
		
        [BsonElement]
        [ProtoMember(1)]
        private List<MonsterSealConfig> list = new List<MonsterSealConfig>();
		
        public MonsterSealConfigCategory()
        {
            Instance = this;
        }
        
        public void Merge(object o)
        {
            MonsterSealConfigCategory s = o as MonsterSealConfigCategory;
            this.list.AddRange(s.list);
        }
		
        public override void EndInit()
        {
            foreach (MonsterSealConfig config in list)
            {
                config.EndInit();
                this.dict.Add(config.Id, config);
            }            
            this.AfterEndInit();
        }
		
        public MonsterSealConfig Get(int id)
        {
            this.dict.TryGetValue(id, out MonsterSealConfig item);

            if (item == null)
            {
                throw new Exception($"配置找不到，配置表名: {nameof (MonsterSealConfig)}，配置id: {id}");
            }

            return item;
        }
		
        public bool Contain(int id)
        {
            return this.dict.ContainsKey(id);
        }

        public Dictionary<int, MonsterSealConfig> GetAll()
        {
            return this.dict;
        }

        public MonsterSealConfig GetOne()
        {
            if (this.dict == null || this.dict.Count <= 0)
            {
                return null;
            }
            return this.dict.Values.GetEnumerator().Current;
        }
    }

    [ProtoContract]
	public partial class MonsterSealConfig: ProtoObject, IConfig
	{
		/// <summary>ID</summary>
		[ProtoMember(1)]
		public int Id { get; set; }
		/// <summary>StartLevel</summary>
		[ProtoMember(2)]
		public int StartLevel { get; set; }
		/// <summary>EndLevel</summary>
		[ProtoMember(3)]
		public int EndLevel { get; set; }
		/// <summary>Atk</summary>
		[ProtoMember(4)]
		public string Atk { get; set; }
		/// <summary>RiseAtk</summary>
		[ProtoMember(5)]
		public double RiseAtk { get; set; }
		/// <summary>Def</summary>
		[ProtoMember(6)]
		public string Def { get; set; }
		/// <summary>RiseDef</summary>
		[ProtoMember(7)]
		public double RiseDef { get; set; }
		/// <summary>Hp</summary>
		[ProtoMember(8)]
		public string Hp { get; set; }
		/// <summary>RiseHp</summary>
		[ProtoMember(9)]
		public double RiseHp { get; set; }
		/// <summary>DamageIncrea</summary>
		[ProtoMember(10)]
		public int DamageIncrea { get; set; }
		/// <summary>DiRise</summary>
		[ProtoMember(11)]
		public double DiRise { get; set; }
		/// <summary>DamageResist</summary>
		[ProtoMember(12)]
		public int DamageResist { get; set; }
		/// <summary>DrRise</summary>
		[ProtoMember(13)]
		public double DrRise { get; set; }
		/// <summary>MulDamageResist</summary>
		[ProtoMember(14)]
		public int MulDamageResist { get; set; }
		/// <summary>MulDrRise</summary>
		[ProtoMember(15)]
		public double MulDrRise { get; set; }
		/// <summary>CritRate</summary>
		[ProtoMember(16)]
		public int CritRate { get; set; }
		/// <summary>CrRise</summary>
		[ProtoMember(17)]
		public double CrRise { get; set; }
		/// <summary>CritDamage</summary>
		[ProtoMember(18)]
		public int CritDamage { get; set; }
		/// <summary>CrdRise</summary>
		[ProtoMember(19)]
		public double CrdRise { get; set; }
		/// <summary>Accuracy</summary>
		[ProtoMember(20)]
		public int Accuracy { get; set; }
		/// <summary>RiseAccuracy</summary>
		[ProtoMember(21)]
		public double RiseAccuracy { get; set; }
		/// <summary>Miss</summary>
		[ProtoMember(22)]
		public int Miss { get; set; }
		/// <summary>RiseMiss</summary>
		[ProtoMember(23)]
		public double RiseMiss { get; set; }
		/// <summary>Lucky</summary>
		[ProtoMember(24)]
		public int Lucky { get; set; }
		/// <summary>Curse</summary>
		[ProtoMember(25)]
		public int Curse { get; set; }
		/// <summary>Speed</summary>
		[ProtoMember(26)]
		public int Speed { get; set; }
		/// <summary>Gold</summary>
		[ProtoMember(27)]
		public long Gold { get; set; }
		/// <summary>GoldRise</summary>
		[ProtoMember(28)]
		public long GoldRise { get; set; }

	}
}
