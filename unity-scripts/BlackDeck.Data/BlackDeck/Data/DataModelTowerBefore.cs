using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelTowerBefore : DataModelBase
{
	[JsonProperty("a")]
	public ObscuredBool IsActive;

	[JsonProperty("mp")]
	public ObscuredInt MaxProgress;

	[JsonProperty("lp")]
	public ObscuredInt LastProgress;

	[JsonProperty("mf")]
	public ObscuredInt MaxFloor;

	[JsonProperty("rt")]
	public ObscuredInt CheckpointRewardTaken;

	[JsonProperty("lt")]
	public Dictionary<int, DataModelTowerLoot> Loot { get; set; }

	[JsonIgnore]
	[ProtoMember(1, Name = "IsActive")]
	public bool IsActiveProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "MaxProgress")]
	[JsonIgnore]
	public int MaxProgressProto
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
	[ProtoMember(3, Name = "LastProgress")]
	public int LastProgressProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(4, Name = "MaxFloor")]
	[JsonIgnore]
	public int MaxFloorProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(5, Name = "CheckpointRewardTaken")]
	[JsonIgnore]
	public int CheckpointRewardTakenProto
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
	[ProtoMember(6, Name = "Loot")]
	public Dictionary<int, DataModelTowerLoot> LootProto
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
