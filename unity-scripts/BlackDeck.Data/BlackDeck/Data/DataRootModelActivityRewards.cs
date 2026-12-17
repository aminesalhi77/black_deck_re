using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelActivityRewards : DataRootModelBase
{
	[JsonProperty("Rewards")]
	public List<DataModelActivityReward> Rewards;

	[JsonIgnore]
	[ProtoMember(1, Name = "Rewards")]
	public List<DataModelActivityReward> RewardsProto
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
