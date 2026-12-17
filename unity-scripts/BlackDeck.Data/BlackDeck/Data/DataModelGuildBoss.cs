using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataModelGuildBoss : DataModelBase, IDataModelGuildBoss
{
	[JsonProperty("r")]
	internal ObscuredInt revision;

	[JsonProperty("ia")]
	internal ObscuredBool isActive;

	[JsonProperty("d")]
	internal Dictionary<ConfigEnums.GuildBossDifficulty, DataModelGuildBossDifficulty> difficulties;

	[JsonProperty("op")]
	internal ConfigEnums.GuildBossDifficulty openDifficulty;

	[JsonIgnore]
	int IDataModelGuildBoss.Revision => 0;

	[JsonIgnore]
	bool IDataModelGuildBoss.IsActive => false;

	[JsonIgnore]
	IReadOnlyDictionary<ConfigEnums.GuildBossDifficulty, IDataModelGuildBossDifficulty> IDataModelGuildBoss.Difficulties => null;

	[JsonIgnore]
	ConfigEnums.GuildBossDifficulty IDataModelGuildBoss.OpenDifficulty => ConfigEnums.GuildBossDifficulty.None;

	[ProtoMember(1, Name = "revision")]
	[JsonIgnore]
	public int revisionProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "isActive")]
	[JsonIgnore]
	public bool isActiveProto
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
	[ProtoMember(3, Name = "difficulties")]
	public IDictionary<int, DataModelGuildBossDifficulty> difficultiesProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(4, Name = "openDifficulty")]
	[JsonIgnore]
	public int openDifficultyProto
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
	public DataModelGuildBoss()
	{
	}

	internal DataModelGuildBoss(int revision, bool isActive)
	{
	}
}
