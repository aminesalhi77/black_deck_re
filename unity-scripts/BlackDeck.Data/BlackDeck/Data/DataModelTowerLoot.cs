using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelTowerLoot : DataModelBase, IDataModelTowerLoot
{
	[JsonIgnore]
	IReadOnlyList<IDataModelItem> IDataModelTowerLoot.GetGoldReward => null;

	[JsonIgnore]
	IReadOnlyList<IDataModelItem> IDataModelTowerLoot.GetChestReward => null;

	[JsonIgnore]
	IReadOnlyList<IDataModelItem> IDataModelTowerLoot.GetChestFinalReward => null;

	[JsonIgnore]
	IReadOnlyList<IDataModelItem> IDataModelTowerLoot.GetCheckPointReward => null;

	[JsonProperty("g")]
	public List<DataModelItem> GoldReward { get; private set; }

	[JsonProperty("r")]
	public List<DataModelItem> ChestReward { get; private set; }

	[JsonProperty("f")]
	public List<DataModelItem> ChestFinalReward { get; private set; }

	[JsonProperty("p")]
	public List<DataModelItem> CheckPointReward { get; private set; }

	[JsonIgnore]
	[ProtoMember(1, Name = "GoldReward")]
	public List<DataModelItem> GoldRewardProto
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
	[ProtoMember(2, Name = "ChestReward")]
	public List<DataModelItem> ChestRewardProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "ChestFinalReward")]
	[JsonIgnore]
	public List<DataModelItem> ChestFinalRewardProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(4, Name = "CheckPointReward")]
	[JsonIgnore]
	public List<DataModelItem> CheckPointRewardProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonConstructor]
	public DataModelTowerLoot()
	{
	}

	public DataModelTowerLoot(IReadOnlyList<DataModelItem> goldRewards, IReadOnlyList<DataModelItem> chestRewards, IReadOnlyList<DataModelItem> chestFinalRewards, IReadOnlyList<DataModelItem> chestPointRewards)
	{
	}
}
