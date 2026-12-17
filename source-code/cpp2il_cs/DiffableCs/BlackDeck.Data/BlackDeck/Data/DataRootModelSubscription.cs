namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelSubscription : DataRootModelBase
{
	[JsonProperty("SubscriptionId")]
	public ObscuredString SubscriptionId; //Field offset: 0x10
	[JsonProperty("SubscriptionRewardTime")]
	public ObscuredLong SubscriptionRewardTime; //Field offset: 0x18

	[JsonIgnore]
	[ProtoMember(1, Name = "SubscriptionId")]
	public string SubscriptionIdProto
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "SubscriptionRewardTime")]
	public long SubscriptionRewardTimeProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	public DataRootModelSubscription() { }

	public string get_SubscriptionIdProto() { }

	public long get_SubscriptionRewardTimeProto() { }

	public void set_SubscriptionIdProto(string value) { }

	public void set_SubscriptionRewardTimeProto(long value) { }

}

