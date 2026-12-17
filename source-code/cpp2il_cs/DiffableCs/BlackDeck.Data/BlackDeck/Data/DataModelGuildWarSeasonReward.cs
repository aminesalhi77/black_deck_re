namespace BlackDeck.Data;

[ProtoContract]
public class DataModelGuildWarSeasonReward : DataModelBase, IDataModelGuildWarSeasonReward
{
	[JsonProperty("w")]
	internal ObscuredInt week; //Field offset: 0x10
	[JsonProperty("y")]
	internal ObscuredInt year; //Field offset: 0x24
	[JsonProperty("ic")]
	internal ObscuredBool isClaimed; //Field offset: 0x38

	[JsonIgnore]
	private override bool BlackDeck.IDataModelGuildWarSeasonReward.IsClaimed
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelGuildWarSeasonReward.Week
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override int BlackDeck.IDataModelGuildWarSeasonReward.Year
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "isClaimed")]
	public bool isClaimedProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "week")]
	public int weekProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "year")]
	public int yearProto
	{
		 get { } //Length: 48
		 set { } //Length: 64
	}

	[JsonConstructor]
	public DataModelGuildWarSeasonReward() { }

	internal DataModelGuildWarSeasonReward(int week, int year) { }

	private override bool BlackDeck.IDataModelGuildWarSeasonReward.get_IsClaimed() { }

	private override int BlackDeck.IDataModelGuildWarSeasonReward.get_Week() { }

	private override int BlackDeck.IDataModelGuildWarSeasonReward.get_Year() { }

	public bool get_isClaimedProto() { }

	public int get_weekProto() { }

	public int get_yearProto() { }

	public void set_isClaimedProto(bool value) { }

	public void set_weekProto(int value) { }

	public void set_yearProto(int value) { }

}

