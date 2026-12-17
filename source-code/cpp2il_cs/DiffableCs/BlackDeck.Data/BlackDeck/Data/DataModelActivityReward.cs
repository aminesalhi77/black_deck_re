namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelActivityReward : DataModelBase, IDataModelRewardActivity
{
	[JsonProperty("r")]
	public List<DataModelItem> Rewards; //Field offset: 0x10
	[JsonProperty("c")]
	public ObscuredBool IsClaim; //Field offset: 0x18

	[JsonIgnore]
	private override bool BlackDeck.IDataModelRewardActivity.IsClaim
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override IReadOnlyList<IDataModelItem> BlackDeck.IDataModelRewardActivity.Rewards
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "IsClaim")]
	public bool IsClaimProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Rewards")]
	public List<DataModelItem> RewardsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelActivityReward() { }

	internal DataModelActivityReward(IReadOnlyList<DataModelItem> rewards, bool isClaim) { }

	private override bool BlackDeck.IDataModelRewardActivity.get_IsClaim() { }

	private override IReadOnlyList<IDataModelItem> BlackDeck.IDataModelRewardActivity.get_Rewards() { }

	public bool get_IsClaimProto() { }

	public List<DataModelItem> get_RewardsProto() { }

	public void set_IsClaimProto(bool value) { }

	public void set_RewardsProto(List<DataModelItem> value) { }

}

