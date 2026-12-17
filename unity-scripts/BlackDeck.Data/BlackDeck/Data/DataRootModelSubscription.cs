using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelSubscription : DataRootModelBase
{
	[JsonProperty("SubscriptionId")]
	public ObscuredString SubscriptionId;

	[JsonProperty("SubscriptionRewardTime")]
	public ObscuredLong SubscriptionRewardTime;

	[ProtoMember(1, Name = "SubscriptionId")]
	[JsonIgnore]
	public string SubscriptionIdProto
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
	[ProtoMember(2, Name = "SubscriptionRewardTime")]
	public long SubscriptionRewardTimeProto
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}
}
