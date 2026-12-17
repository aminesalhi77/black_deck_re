namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataModelGuildWarDailyReward : DataModelBase, IDataModelGuildWarDailyReward
{
	[JsonProperty("wi")]
	internal ObscuredString warId; //Field offset: 0x10
	[JsonProperty("ic")]
	internal ObscuredBool isClaimed; //Field offset: 0x18
	[JsonProperty("gi")]
	internal ObscuredString guildId; //Field offset: 0x28
	[JsonProperty("stt")]
	internal ObscuredLong startTimeTicks; //Field offset: 0x30

	[JsonIgnore]
	private override string BlackDeck.IDataModelGuildWarDailyReward.GuildId
	{
		private get { } //Length: 12
	}

	[JsonIgnore]
	private override bool BlackDeck.IDataModelGuildWarDailyReward.IsClaimed
	{
		private get { } //Length: 20
	}

	[JsonIgnore]
	private override long BlackDeck.IDataModelGuildWarDailyReward.StartTimeTicks
	{
		private get { } //Length: 48
	}

	[JsonIgnore]
	private override string BlackDeck.IDataModelGuildWarDailyReward.WarId
	{
		private get { } //Length: 12
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "guildId")]
	public string guildIdProto
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "isClaimed")]
	public bool isClaimedProto
	{
		 get { } //Length: 20
		 set { } //Length: 36
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "startTimeTicks")]
	public long startTimeTicksProto
	{
		 get { } //Length: 48
		 set { } //Length: 68
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "warId")]
	public string warIdProto
	{
		 get { } //Length: 12
		 set { } //Length: 40
	}

	[JsonConstructor]
	public DataModelGuildWarDailyReward() { }

	internal DataModelGuildWarDailyReward(string warId, string guildId, long startTimeTicks) { }

	private override string BlackDeck.IDataModelGuildWarDailyReward.get_GuildId() { }

	private override bool BlackDeck.IDataModelGuildWarDailyReward.get_IsClaimed() { }

	private override long BlackDeck.IDataModelGuildWarDailyReward.get_StartTimeTicks() { }

	private override string BlackDeck.IDataModelGuildWarDailyReward.get_WarId() { }

	public string get_guildIdProto() { }

	public bool get_isClaimedProto() { }

	public long get_startTimeTicksProto() { }

	public string get_warIdProto() { }

	public void set_guildIdProto(string value) { }

	public void set_isClaimedProto(bool value) { }

	public void set_startTimeTicksProto(long value) { }

	public void set_warIdProto(string value) { }

}

