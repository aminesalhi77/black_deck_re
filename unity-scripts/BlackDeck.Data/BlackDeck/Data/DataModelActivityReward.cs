using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelActivityReward : DataModelBase, IDataModelRewardActivity
{
	[JsonProperty("r")]
	public List<DataModelItem> Rewards;

	[JsonProperty("c")]
	public ObscuredBool IsClaim;

	[JsonIgnore]
	IReadOnlyList<IDataModelItem> IDataModelRewardActivity.Rewards => null;

	[JsonIgnore]
	bool IDataModelRewardActivity.IsClaim => false;

	[ProtoMember(1, Name = "Rewards")]
	[JsonIgnore]
	public List<DataModelItem> RewardsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(2, Name = "IsClaim")]
	[JsonIgnore]
	public bool IsClaimProto
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[JsonConstructor]
	public DataModelActivityReward()
	{
	}

	internal DataModelActivityReward(IReadOnlyList<DataModelItem> rewards, bool isClaim)
	{
	}
}
