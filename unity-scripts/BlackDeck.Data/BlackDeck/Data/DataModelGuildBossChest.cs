using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataModelGuildBossChest : DataModelBase, IDataModelGuildBossChest
{
	[JsonProperty("c")]
	internal ObscuredString chest;

	[JsonProperty("d")]
	internal ObscuredInt damage;

	[JsonProperty("r")]
	internal GuildBossChestRewardType rewardType;

	[JsonIgnore]
	string IDataModelGuildBossChest.Chest => null;

	[JsonIgnore]
	int IDataModelGuildBossChest.Damage => 0;

	[JsonIgnore]
	GuildBossChestRewardType IDataModelGuildBossChest.RewardType => GuildBossChestRewardType.None;

	[ProtoMember(1, Name = "chest")]
	[JsonIgnore]
	public string chestProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "damage")]
	public int damageProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "rewardType")]
	public int rewardTypeProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[JsonConstructor]
	public DataModelGuildBossChest()
	{
	}

	internal DataModelGuildBossChest(string chest, int damage, GuildBossChestRewardType rewardType)
	{
	}
}
