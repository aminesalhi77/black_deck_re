using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataRootModelGuildBosses : DataRootModelBase, IDataModelGuildBosses
{
	[JsonProperty("b")]
	internal Dictionary<ConfigEnums.GuildBossType, DataModelGuildBoss> bosses;

	[JsonProperty("uc")]
	internal List<ObscuredString> usedCards;

	[JsonProperty("ius")]
	internal ObscuredBool isUnlockedShow;

	[JsonProperty("ia")]
	internal ObscuredBool isAlert;

	[JsonIgnore]
	[ProtoMember(1, Name = "bosses")]
	public IDictionary<int, DataModelGuildBoss> bossesProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "usedCards")]
	[JsonIgnore]
	public IList<string> usedCardsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "isUnlockedShow")]
	[JsonIgnore]
	public bool isUnlockedShowProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(4, Name = "isAlert")]
	[JsonIgnore]
	public bool isAlertProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[JsonIgnore]
	IReadOnlyDictionary<ConfigEnums.GuildBossType, IDataModelGuildBoss> IDataModelGuildBosses.Bosses => null;

	[JsonIgnore]
	IReadOnlyList<string> IDataModelGuildBosses.UsedCards => null;

	[JsonIgnore]
	bool IDataModelGuildBosses.IsUnlockedShow => false;

	[JsonIgnore]
	bool IDataModelGuildBosses.IsAlert => false;
}
