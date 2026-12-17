using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelTower : DataRootModelBase, IDataModelTower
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

	[JsonProperty("psi")]
	public Dictionary<string, ObscuredInt> PricesShiftIndex;

	[JsonProperty("WasShownOpenPopup")]
	public bool WasShownOpenPopup;

	[ProtoMember(1, Name = "IsActive")]
	[JsonIgnore]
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

	[JsonIgnore]
	[ProtoMember(2, Name = "MaxProgress")]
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

	[ProtoMember(3, Name = "LastProgress")]
	[JsonIgnore]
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

	[JsonIgnore]
	[ProtoMember(5, Name = "CheckpointRewardTaken")]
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

	[ProtoMember(6, Name = "Loot")]
	[JsonIgnore]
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

	[ProtoMember(7, Name = "PricesShiftIndex")]
	[JsonIgnore]
	public IDictionary<string, int> PricesShiftIndexProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(8, Name = "WasShownOpenPopup")]
	[JsonIgnore]
	public bool WasShownOpenPopupProto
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
	bool IDataModelTower.IsActive => false;

	[JsonIgnore]
	int IDataModelTower.MaxProgress => 0;

	[JsonIgnore]
	int IDataModelTower.LastProgress => 0;

	[JsonIgnore]
	int IDataModelTower.MaxFloor => 0;

	[JsonIgnore]
	IReadOnlyDictionary<string, int> IDataModelTower.PricesShiftIndex => null;

	[JsonIgnore]
	bool IDataModelTower.WasShownOpenPopup => false;

	[JsonProperty("lt")]
	public Dictionary<int, DataModelTowerLoot> Loot { get; set; }

	public void ResetTower()
	{
	}

	public bool UpdateTowerEvents()
	{
		return false;
	}
}
