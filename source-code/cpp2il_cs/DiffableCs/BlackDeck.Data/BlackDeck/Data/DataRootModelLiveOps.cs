namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public class DataRootModelLiveOps : DataRootModelBase, IDataRootModelLiveOps
{
	[CompilerGenerated]
	private Dictionary<String, DataModelLiveOps> <LiveOps>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private DataModelTempleRaiding <TempleRaiding>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private DataModelBattlePass <BattlePass>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Dictionary<String, DataModelBotsState> <BotsState>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Dictionary<String, Int32> <SeasonShownNewWeekPopUps>k__BackingField; //Field offset: 0x30

	[JsonProperty("BattlePass")]
	public internal DataModelBattlePass BattlePass
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "BattlePass")]
	public DataModelBattlePass BattlePassProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	private override IDataModelBattlePass BlackDeck.IDataRootModelLiveOps.BattlePass
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyDictionary<String, IDataModelLiveOps> BlackDeck.IDataRootModelLiveOps.LiveOps
	{
		private get { } //Length: 72
	}

	[JsonIgnore]
	private override IReadOnlyDictionary<String, Int32> BlackDeck.IDataRootModelLiveOps.SeasonShownNewWeekPopUps
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IDataModelTempleRaiding BlackDeck.IDataRootModelLiveOps.TempleRaiding
	{
		private get { } //Length: 8
	}

	[JsonProperty("BotsState")]
	public internal Dictionary<String, DataModelBotsState> BotsState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "BotsState")]
	public Dictionary<String, DataModelBotsState> BotsStateProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("LiveOps")]
	public internal Dictionary<String, DataModelLiveOps> LiveOps
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "LiveOps")]
	public Dictionary<String, DataModelLiveOps> LiveOpsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("SeasonShownNewWeekPopUps")]
	public internal Dictionary<String, Int32> SeasonShownNewWeekPopUps
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "SeasonShownNewWeekPopUps")]
	public Dictionary<String, Int32> SeasonShownNewWeekPopUpsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("TempleRaiding")]
	public internal DataModelTempleRaiding TempleRaiding
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "TempleRaiding")]
	public DataModelTempleRaiding TempleRaidingProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataRootModelLiveOps() { }

	private override IDataModelBattlePass BlackDeck.IDataRootModelLiveOps.get_BattlePass() { }

	private override IReadOnlyDictionary<String, IDataModelLiveOps> BlackDeck.IDataRootModelLiveOps.get_LiveOps() { }

	private override IReadOnlyDictionary<String, Int32> BlackDeck.IDataRootModelLiveOps.get_SeasonShownNewWeekPopUps() { }

	private override IDataModelTempleRaiding BlackDeck.IDataRootModelLiveOps.get_TempleRaiding() { }

	[CompilerGenerated]
	public DataModelBattlePass get_BattlePass() { }

	public DataModelBattlePass get_BattlePassProto() { }

	[CompilerGenerated]
	public Dictionary<String, DataModelBotsState> get_BotsState() { }

	public Dictionary<String, DataModelBotsState> get_BotsStateProto() { }

	[CompilerGenerated]
	public Dictionary<String, DataModelLiveOps> get_LiveOps() { }

	public Dictionary<String, DataModelLiveOps> get_LiveOpsProto() { }

	[CompilerGenerated]
	public Dictionary<String, Int32> get_SeasonShownNewWeekPopUps() { }

	public Dictionary<String, Int32> get_SeasonShownNewWeekPopUpsProto() { }

	[CompilerGenerated]
	public DataModelTempleRaiding get_TempleRaiding() { }

	public DataModelTempleRaiding get_TempleRaidingProto() { }

	[CompilerGenerated]
	internal void set_BattlePass(DataModelBattlePass value) { }

	public void set_BattlePassProto(DataModelBattlePass value) { }

	[CompilerGenerated]
	internal void set_BotsState(Dictionary<String, DataModelBotsState> value) { }

	public void set_BotsStateProto(Dictionary<String, DataModelBotsState> value) { }

	[CompilerGenerated]
	internal void set_LiveOps(Dictionary<String, DataModelLiveOps> value) { }

	public void set_LiveOpsProto(Dictionary<String, DataModelLiveOps> value) { }

	[CompilerGenerated]
	internal void set_SeasonShownNewWeekPopUps(Dictionary<String, Int32> value) { }

	public void set_SeasonShownNewWeekPopUpsProto(Dictionary<String, Int32> value) { }

	[CompilerGenerated]
	internal void set_TempleRaiding(DataModelTempleRaiding value) { }

	public void set_TempleRaidingProto(DataModelTempleRaiding value) { }

}

