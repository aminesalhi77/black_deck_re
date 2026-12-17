namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelOffersState : DataRootModelBase, IDataModelOffersState
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<DataModelOfferActive, IDataOfferBase> <>9__68_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<DataModelOfferInactive, IDataOfferBase> <>9__68_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal IDataOfferBase <BlackDeck.IDataModelOffersState.get_AllOffers>b__68_0(DataModelOfferActive o) { }

		[NullableContext(0)]
		internal IDataOfferBase <BlackDeck.IDataModelOffersState.get_AllOffers>b__68_1(DataModelOfferInactive o) { }

	}

	[JsonProperty("ActiveOffers")]
	public List<DataModelOfferActive> activeOffers; //Field offset: 0x10
	[JsonProperty("ScheduledTriggers")]
	public List<DataModelOfferTrigger> scheduledTriggers; //Field offset: 0x18
	[JsonProperty("WeightModifiers")]
	public Dictionary<String, DataOffersStateWeight> weightModifiers; //Field offset: 0x20
	[JsonProperty("Cooldown")]
	public Dictionary<String, DataModelOffersCooldown> cooldown; //Field offset: 0x28
	[JsonProperty("ShowPopupCooldown")]
	public Dictionary<String, DataModelOffersCooldown> showPopupCooldown; //Field offset: 0x30
	[JsonProperty("OffersStats")]
	public DataModelOffersStats offersStats; //Field offset: 0x38
	[JsonProperty("StarterState")]
	public DataModelOffersStarterState starterState; //Field offset: 0x40
	[JsonProperty("StatisticResets")]
	public Dictionary<String, DateTime> statisticResets; //Field offset: 0x48
	[JsonProperty("StartTimeCooldown")]
	public Dictionary<String, DateTime> startTimeCooldown; //Field offset: 0x50
	[JsonProperty("StatisticSet")]
	public Dictionary<String, DataModelOffersStatistics> statisticSet; //Field offset: 0x58
	[JsonProperty("StatisticAdd")]
	public Dictionary<String, DataModelOffersStatistics> statisticAdd; //Field offset: 0x60
	[JsonProperty("RemovedOffers")]
	public List<DataModelOfferInactive> removedOffers; //Field offset: 0x68
	[JsonProperty("EssenseOfferGeneration")]
	public List<ResourceType> essenseOfferGeneration; //Field offset: 0x70
	[JsonProperty("BlockOfferGroup")]
	public List<String> blockOfferGroup; //Field offset: 0x78
	[JsonProperty("ScheduledAllTriggers")]
	public List<DataModelOfferTrigger> scheduledAllTriggers; //Field offset: 0x80

	[JsonIgnore]
	[ProtoMember(1, Name = "activeOffers")]
	public List<DataModelOfferActive> activeOffersProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyList<IDataOfferActive> BlackDeck.IDataModelOffersState.ActiveOffers
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyList<IDataOfferBase> BlackDeck.IDataModelOffersState.AllOffers
	{
		private get { } //Length: 528
	}

	[JsonIgnore]
	private override IReadOnlyDictionary<String, IDataOffersStateCooldown> BlackDeck.IDataModelOffersState.Cooldown
	{
		private get { } //Length: 72
	}

	[JsonIgnore]
	private override IReadOnlyList<ResourceType> BlackDeck.IDataModelOffersState.EssenseOfferGeneration
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IDataOffersStateStats BlackDeck.IDataModelOffersState.OffersStats
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyList<IDataOfferInactive> BlackDeck.IDataModelOffersState.RemovedOffers
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyList<IDataOffersStateTriggers> BlackDeck.IDataModelOffersState.ScheduledAllTriggers
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyList<IDataOffersStateTriggers> BlackDeck.IDataModelOffersState.ScheduledTriggers
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyDictionary<String, IDataOffersStateCooldown> BlackDeck.IDataModelOffersState.ShowPopupCooldown
	{
		private get { } //Length: 72
	}

	[JsonIgnore]
	private override IDataStarterState BlackDeck.IDataModelOffersState.StarterState
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyDictionary<String, DateTime> BlackDeck.IDataModelOffersState.StartTimeCooldown
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyDictionary<String, DateTime> BlackDeck.IDataModelOffersState.StatisticResets
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	private override IReadOnlyDictionary<String, IDataOffersStateWeight> BlackDeck.IDataModelOffersState.WeightModifiers
	{
		private get { } //Length: 72
	}

	[JsonIgnore]
	[ProtoMember(14, Name = "blockOfferGroup")]
	public List<String> blockOfferGroupProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "cooldown")]
	public Dictionary<String, DataModelOffersCooldown> cooldownProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(13, Name = "essenseOfferGeneration")]
	public IList<Int32> essenseOfferGenerationProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "offersStats")]
	public DataModelOffersStats offersStatsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(12, Name = "removedOffers")]
	public List<DataModelOfferInactive> removedOffersProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(15, Name = "scheduledAllTriggers")]
	public List<DataModelOfferTrigger> scheduledAllTriggersProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "scheduledTriggers")]
	public List<DataModelOfferTrigger> scheduledTriggersProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "showPopupCooldown")]
	public Dictionary<String, DataModelOffersCooldown> showPopupCooldownProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "starterState")]
	public DataModelOffersStarterState starterStateProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(9, Name = "startTimeCooldown")]
	public IDictionary<String, Int64> startTimeCooldownProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(11, Name = "statisticAdd")]
	public Dictionary<String, DataModelOffersStatistics> statisticAddProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(8, Name = "statisticResets")]
	public IDictionary<String, Int64> statisticResetsProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonIgnore]
	[ProtoMember(10, Name = "statisticSet")]
	public Dictionary<String, DataModelOffersStatistics> statisticSetProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "weightModifiers")]
	public Dictionary<String, DataOffersStateWeight> weightModifiersProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelOffersState() { }

	private override IReadOnlyList<IDataOfferActive> BlackDeck.IDataModelOffersState.get_ActiveOffers() { }

	private override IReadOnlyList<IDataOfferBase> BlackDeck.IDataModelOffersState.get_AllOffers() { }

	private override IReadOnlyDictionary<String, IDataOffersStateCooldown> BlackDeck.IDataModelOffersState.get_Cooldown() { }

	private override IReadOnlyList<ResourceType> BlackDeck.IDataModelOffersState.get_EssenseOfferGeneration() { }

	private override IDataOffersStateStats BlackDeck.IDataModelOffersState.get_OffersStats() { }

	private override IReadOnlyList<IDataOfferInactive> BlackDeck.IDataModelOffersState.get_RemovedOffers() { }

	private override IReadOnlyList<IDataOffersStateTriggers> BlackDeck.IDataModelOffersState.get_ScheduledAllTriggers() { }

	private override IReadOnlyList<IDataOffersStateTriggers> BlackDeck.IDataModelOffersState.get_ScheduledTriggers() { }

	private override IReadOnlyDictionary<String, IDataOffersStateCooldown> BlackDeck.IDataModelOffersState.get_ShowPopupCooldown() { }

	private override IDataStarterState BlackDeck.IDataModelOffersState.get_StarterState() { }

	private override IReadOnlyDictionary<String, DateTime> BlackDeck.IDataModelOffersState.get_StartTimeCooldown() { }

	private override IReadOnlyDictionary<String, DateTime> BlackDeck.IDataModelOffersState.get_StatisticResets() { }

	private override IReadOnlyDictionary<String, IDataOffersStateWeight> BlackDeck.IDataModelOffersState.get_WeightModifiers() { }

	public List<DataModelOfferActive> get_activeOffersProto() { }

	public List<String> get_blockOfferGroupProto() { }

	public Dictionary<String, DataModelOffersCooldown> get_cooldownProto() { }

	public IList<Int32> get_essenseOfferGenerationProto() { }

	public DataModelOffersStats get_offersStatsProto() { }

	public List<DataModelOfferInactive> get_removedOffersProto() { }

	public List<DataModelOfferTrigger> get_scheduledAllTriggersProto() { }

	public List<DataModelOfferTrigger> get_scheduledTriggersProto() { }

	public Dictionary<String, DataModelOffersCooldown> get_showPopupCooldownProto() { }

	public DataModelOffersStarterState get_starterStateProto() { }

	public IDictionary<String, Int64> get_startTimeCooldownProto() { }

	public Dictionary<String, DataModelOffersStatistics> get_statisticAddProto() { }

	public IDictionary<String, Int64> get_statisticResetsProto() { }

	public Dictionary<String, DataModelOffersStatistics> get_statisticSetProto() { }

	public Dictionary<String, DataOffersStateWeight> get_weightModifiersProto() { }

	public void set_activeOffersProto(List<DataModelOfferActive> value) { }

	public void set_blockOfferGroupProto(List<String> value) { }

	public void set_cooldownProto(Dictionary<String, DataModelOffersCooldown> value) { }

	public void set_essenseOfferGenerationProto(IList<Int32> value) { }

	public void set_offersStatsProto(DataModelOffersStats value) { }

	public void set_removedOffersProto(List<DataModelOfferInactive> value) { }

	public void set_scheduledAllTriggersProto(List<DataModelOfferTrigger> value) { }

	public void set_scheduledTriggersProto(List<DataModelOfferTrigger> value) { }

	public void set_showPopupCooldownProto(Dictionary<String, DataModelOffersCooldown> value) { }

	public void set_starterStateProto(DataModelOffersStarterState value) { }

	public void set_startTimeCooldownProto(IDictionary<String, Int64> value) { }

	public void set_statisticAddProto(Dictionary<String, DataModelOffersStatistics> value) { }

	public void set_statisticResetsProto(IDictionary<String, Int64> value) { }

	public void set_statisticSetProto(Dictionary<String, DataModelOffersStatistics> value) { }

	public void set_weightModifiersProto(Dictionary<String, DataOffersStateWeight> value) { }

}

