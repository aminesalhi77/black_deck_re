namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataRootModelGuildWars : DataRootModelBase, IDataModelGuildWars
{
	[JsonProperty("cw")]
	internal ObscuredString currentWarId; //Field offset: 0x10
	[JsonProperty("uc")]
	internal List<ObscuredString> usedCards; //Field offset: 0x18
	[JsonProperty("dr")]
	internal List<DataModelGuildWarDailyReward> dailyRewards; //Field offset: 0x20
	[JsonProperty("jd")]
	internal ObscuredLong joinDateTicks; //Field offset: 0x28
	[JsonProperty("sr")]
	internal List<DataModelGuildWarSeasonReward> seasonRewards; //Field offset: 0x50
	[JsonProperty("inwa")]
	internal ObscuredBool isNewWarAlert; //Field offset: 0x58
	[JsonProperty("wert")]
	internal ObscuredLong warEnergyRefreshTimeTicks; //Field offset: 0x68

	[JsonIgnore]
	private override string BlackDeck.IDataModelGuildWars.CurrentWarId
	{
		private get { } //Length: 12
	}

	[JsonIgnore]
	private override IReadOnlyList<IDataModelGuildWarDailyReward> BlackDeck.IDataModelGuildWars.DailyReward
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelGuildWars.IsNewWarAlert
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override long BlackDeck.IDataModelGuildWars.JoinDateTicks
	{
		private get { } //Length: 52
	}

	[JsonIgnore]
	private override IReadOnlyList<IDataModelGuildWarSeasonReward> BlackDeck.IDataModelGuildWars.SeasonRewards
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyList<String> BlackDeck.IDataModelGuildWars.UsedCards
	{
		private get { } //Length: 72
	}

	[JsonIgnore]
	private override long BlackDeck.IDataModelGuildWars.WarEnergyRefreshTimeTicks
	{
		private get { } //Length: 52
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "currentWarId")]
	public string currentWarIdProto
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "dailyRewards")]
	public List<DataModelGuildWarDailyReward> dailyRewardsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "isNewWarAlert")]
	public bool isNewWarAlertProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "joinDateTicks")]
	public long joinDateTicksProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "seasonRewards")]
	public List<DataModelGuildWarSeasonReward> seasonRewardsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "usedCards")]
	public IList<String> usedCardsProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "warEnergyRefreshTimeTicks")]
	public long warEnergyRefreshTimeTicksProto
	{
		 get { } //Length: 52
		 set { } //Length: 72
	}

	[JsonConstructor]
	public DataRootModelGuildWars() { }

	private override string BlackDeck.IDataModelGuildWars.get_CurrentWarId() { }

	private override IReadOnlyList<IDataModelGuildWarDailyReward> BlackDeck.IDataModelGuildWars.get_DailyReward() { }

	private override bool BlackDeck.IDataModelGuildWars.get_IsNewWarAlert() { }

	private override long BlackDeck.IDataModelGuildWars.get_JoinDateTicks() { }

	private override IReadOnlyList<IDataModelGuildWarSeasonReward> BlackDeck.IDataModelGuildWars.get_SeasonRewards() { }

	private override IReadOnlyList<String> BlackDeck.IDataModelGuildWars.get_UsedCards() { }

	private override long BlackDeck.IDataModelGuildWars.get_WarEnergyRefreshTimeTicks() { }

	public string get_currentWarIdProto() { }

	public List<DataModelGuildWarDailyReward> get_dailyRewardsProto() { }

	public bool get_isNewWarAlertProto() { }

	public long get_joinDateTicksProto() { }

	public List<DataModelGuildWarSeasonReward> get_seasonRewardsProto() { }

	public IList<String> get_usedCardsProto() { }

	public long get_warEnergyRefreshTimeTicksProto() { }

	public void set_currentWarIdProto(string value) { }

	public void set_dailyRewardsProto(List<DataModelGuildWarDailyReward> value) { }

	public void set_isNewWarAlertProto(bool value) { }

	public void set_joinDateTicksProto(long value) { }

	public void set_seasonRewardsProto(List<DataModelGuildWarSeasonReward> value) { }

	public void set_usedCardsProto(IList<String> value) { }

	public void set_warEnergyRefreshTimeTicksProto(long value) { }

}

