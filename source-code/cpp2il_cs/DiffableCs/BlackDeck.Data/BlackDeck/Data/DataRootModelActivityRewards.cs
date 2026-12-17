namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelActivityRewards : DataRootModelBase
{
	[JsonProperty("Rewards")]
	public List<DataModelActivityReward> Rewards; //Field offset: 0x10

	[JsonIgnore]
	[ProtoMember(1, Name = "Rewards")]
	public List<DataModelActivityReward> RewardsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelActivityRewards() { }

	public List<DataModelActivityReward> get_RewardsProto() { }

	public void set_RewardsProto(List<DataModelActivityReward> value) { }

}

