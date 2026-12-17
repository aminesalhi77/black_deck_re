using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataModelGuildBossDifficulty : DataModelBase, IDataModelGuildBossDifficulty
{
	[JsonProperty("d")]
	internal ObscuredLong damage;

	[JsonProperty("c")]
	internal List<DataModelGuildBossChest> chests;

	[JsonIgnore]
	long IDataModelGuildBossDifficulty.Damage => 0L;

	[JsonIgnore]
	IReadOnlyList<IDataModelGuildBossChest> IDataModelGuildBossDifficulty.Chests => null;

	[JsonIgnore]
	[ProtoMember(1, Name = "damage")]
	public long damageProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "chests")]
	public List<DataModelGuildBossChest> chestsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}
}
