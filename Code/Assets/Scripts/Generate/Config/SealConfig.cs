using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using ProtoBuf;

namespace Game
{
    [ProtoContract]
    [Config]
    public partial class SealConfigCategory : ProtoObject, IMerge
    {
        public static SealConfigCategory Instance;
		
        [ProtoIgnore]
        [BsonIgnore]
        private Dictionary<int, SealConfig> dict = new Dictionary<int, SealConfig>();
		
        [BsonElement]
        [ProtoMember(1)]
        private List<SealConfig> list = new List<SealConfig>();
		
        public SealConfigCategory()
        {
            Instance = this;
        }
        
        public void Merge(object o)
        {
            SealConfigCategory s = o as SealConfigCategory;
            this.list.AddRange(s.list);
        }
		
        public override void EndInit()
        {
            foreach (SealConfig config in list)
            {
                config.EndInit();
                this.dict.Add(config.Id, config);
            }            
            this.AfterEndInit();
        }
		
        public SealConfig Get(int id)
        {
            this.dict.TryGetValue(id, out SealConfig item);

            if (item == null)
            {
                throw new Exception($"配置找不到，配置表名: {nameof (SealConfig)}，配置id: {id}");
            }

            return item;
        }
		
        public bool Contain(int id)
        {
            return this.dict.ContainsKey(id);
        }

        public Dictionary<int, SealConfig> GetAll()
        {
            return this.dict;
        }

        public SealConfig GetOne()
        {
            if (this.dict == null || this.dict.Count <= 0)
            {
                return null;
            }
            return this.dict.Values.GetEnumerator().Current;
        }
    }

    [ProtoContract]
	public partial class SealConfig: ProtoObject, IConfig
	{
		/// <summary>ID</summary>
		[ProtoMember(1)]
		public int Id { get; set; }
		/// <summary>Type</summary>
		[ProtoMember(2)]
		public int Type { get; set; }
		/// <summary>SkillId</summary>
		[ProtoMember(3)]
		public int SkillId { get; set; }
		/// <summary>MaxLevel</summary>
		[ProtoMember(4)]
		public int MaxLevel { get; set; }
		/// <summary>Name</summary>
		[ProtoMember(5)]
		public string Name { get; set; }
		/// <summary>Logo</summary>
		[ProtoMember(6)]
		public string Logo { get; set; }
		/// <summary>AtrIdList</summary>
		[ProtoMember(7)]
		public int[] AtrIdList { get; set; }
		/// <summary>AtrVueList</summary>
		[ProtoMember(8)]
		public double[] AtrVueList { get; set; }
		/// <summary>LpAtrId</summary>
		[ProtoMember(9)]
		public int LpAtrId { get; set; }
		/// <summary>LpAtrVue</summary>
		[ProtoMember(10)]
		public int LpAtrVue { get; set; }
		/// <summary>LpAtrVueRequire</summary>
		[ProtoMember(11)]
		public int LpAtrVueRequire { get; set; }
		/// <summary>RuneType</summary>
		[ProtoMember(12)]
		public int RuneType { get; set; }
		/// <summary>RuneId</summary>
		[ProtoMember(13)]
		public int RuneId { get; set; }
		/// <summary>RuneRequireLevel</summary>
		[ProtoMember(14)]
		public int RuneRequireLevel { get; set; }
		/// <summary>RuneMaxLevel</summary>
		[ProtoMember(15)]
		public int RuneMaxLevel { get; set; }
		/// <summary>Quality</summary>
		[ProtoMember(16)]
		public int Quality { get; set; }
		/// <summary>StartLevel</summary>
		[ProtoMember(17)]
		public int StartLevel { get; set; }
		/// <summary>EndLevel</summary>
		[ProtoMember(18)]
		public int EndLevel { get; set; }
		/// <summary>DropRate</summary>
		[ProtoMember(19)]
		public int DropRate { get; set; }
		/// <summary>DropType</summary>
		[ProtoMember(20)]
		public int DropType { get; set; }

	}
}
