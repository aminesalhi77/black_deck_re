using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public class DataModelAdRewards : DataModelBase, IDataModelAdRewards
{
	[JsonProperty("rc")]
	public Dictionary<string, int> rewardCategories;

	[JsonProperty("p")]
	public Dictionary<string, DataModelAdRewardsPlaceCategory> PlaceCategories { get; internal set; }

	[JsonProperty("c")]
	public ObscuredInt Counter { get; internal set; }

	[JsonProperty("tc")]
	public ObscuredInt TowerCounter { get; internal set; }

	public IReadOnlyDictionary<string, int> RewardCategories => null;

	IReadOnlyDictionary<string, IDataModelAdRewardsPlaceCategory> IDataModelAdRewards.Places => null;

	int IDataModelAdRewards.Counter => 0;

	int IDataModelAdRewards.TowerCounter => 0;

	[ProtoMember(1, Name = "rewardCategories")]
	[JsonIgnore]
	public IDictionary<string, int> RewardCategoriesProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "PlaceCategories")]
	[JsonIgnore]
	public IDictionary<string, DataModelAdRewardsPlaceCategory> PlaceCategoriesProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "Counter")]
	[JsonIgnore]
	public int CounterProto
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[ProtoMember(4, Name = "TowerCounter")]
	[JsonIgnore]
	public int TowerCounterProto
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
	public DataModelAdRewards()
	{
	}

	public void ResetDay()
	{
	}

	public void ResetConsecutive()
	{
	}

	public void ResetTowerCounter()
	{
	}

	public void CooldownTowerCounter()
	{
	}
}
