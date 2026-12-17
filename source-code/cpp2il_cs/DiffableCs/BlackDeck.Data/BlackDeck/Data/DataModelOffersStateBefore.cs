namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataModelOffersStateBefore : DataModelBase
{
	[CompilerGenerated]
	private List<DataModelOfferActive> <activeOffers>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private List<DataModelOfferTrigger> <scheduledTriggers>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Dictionary<String, DataOffersStateWeight> <weightModifiers>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Dictionary<String, DataModelOffersCooldown> <cooldown>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Dictionary<String, DataModelOffersCooldown> <showPopupCooldown>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private DataModelOffersStats <offersStats>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private DataModelOffersStarterState <starterState>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private Dictionary<String, DateTime> <statisticResets>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Dictionary<String, DateTime> <startTimeCooldown>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Dictionary<String, DataModelOffersStatistics> <statisticSet>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private Dictionary<String, DataModelOffersStatistics> <statisticAdd>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private List<DataModelOfferInactive> <removedOffers>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private List<ResourceType> <essenseOfferGeneration>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private List<String> <blockOfferGroup>k__BackingField; //Field offset: 0x78

	[JsonProperty("ActiveOffers")]
	public private List<DataModelOfferActive> activeOffers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "activeOffers")]
	public List<DataModelOfferActive> activeOffersProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("BlockOfferGroup")]
	public private List<String> blockOfferGroup
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(14, Name = "blockOfferGroup")]
	public List<String> blockOfferGroupProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("Cooldown")]
	public private Dictionary<String, DataModelOffersCooldown> cooldown
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "cooldown")]
	public Dictionary<String, DataModelOffersCooldown> cooldownProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("EssenseOfferGeneration")]
	public private List<ResourceType> essenseOfferGeneration
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(13, Name = "essenseOfferGeneration")]
	public IList<Int32> essenseOfferGenerationProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonProperty("OffersStats")]
	public private DataModelOffersStats offersStats
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(6, Name = "offersStats")]
	public DataModelOffersStats offersStatsProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("RemovedOffers")]
	public private List<DataModelOfferInactive> removedOffers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(12, Name = "removedOffers")]
	public List<DataModelOfferInactive> removedOffersProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("ScheduledTriggers")]
	public private List<DataModelOfferTrigger> scheduledTriggers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "scheduledTriggers")]
	public List<DataModelOfferTrigger> scheduledTriggersProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("ShowPopupCooldown")]
	public private Dictionary<String, DataModelOffersCooldown> showPopupCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "showPopupCooldown")]
	public Dictionary<String, DataModelOffersCooldown> showPopupCooldownProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("StarterState")]
	public private DataModelOffersStarterState starterState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(7, Name = "starterState")]
	public DataModelOffersStarterState starterStateProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("StartTimeCooldown")]
	public private Dictionary<String, DateTime> startTimeCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(9, Name = "startTimeCooldown")]
	public IDictionary<String, Int64> startTimeCooldownProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonProperty("StatisticAdd")]
	public private Dictionary<String, DataModelOffersStatistics> statisticAdd
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(11, Name = "statisticAdd")]
	public Dictionary<String, DataModelOffersStatistics> statisticAddProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("StatisticResets")]
	public private Dictionary<String, DateTime> statisticResets
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(8, Name = "statisticResets")]
	public IDictionary<String, Int64> statisticResetsProto
	{
		 get { } //Length: 72
		 set { } //Length: 180
	}

	[JsonProperty("StatisticSet")]
	public private Dictionary<String, DataModelOffersStatistics> statisticSet
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(10, Name = "statisticSet")]
	public Dictionary<String, DataModelOffersStatistics> statisticSetProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonProperty("WeightModifiers")]
	public private Dictionary<String, DataOffersStateWeight> weightModifiers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(3, Name = "weightModifiers")]
	public Dictionary<String, DataOffersStateWeight> weightModifiersProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[JsonConstructor]
	public DataModelOffersStateBefore() { }

	[CompilerGenerated]
	public List<DataModelOfferActive> get_activeOffers() { }

	public List<DataModelOfferActive> get_activeOffersProto() { }

	[CompilerGenerated]
	public List<String> get_blockOfferGroup() { }

	public List<String> get_blockOfferGroupProto() { }

	[CompilerGenerated]
	public Dictionary<String, DataModelOffersCooldown> get_cooldown() { }

	public Dictionary<String, DataModelOffersCooldown> get_cooldownProto() { }

	[CompilerGenerated]
	public List<ResourceType> get_essenseOfferGeneration() { }

	public IList<Int32> get_essenseOfferGenerationProto() { }

	[CompilerGenerated]
	public DataModelOffersStats get_offersStats() { }

	public DataModelOffersStats get_offersStatsProto() { }

	[CompilerGenerated]
	public List<DataModelOfferInactive> get_removedOffers() { }

	public List<DataModelOfferInactive> get_removedOffersProto() { }

	[CompilerGenerated]
	public List<DataModelOfferTrigger> get_scheduledTriggers() { }

	public List<DataModelOfferTrigger> get_scheduledTriggersProto() { }

	[CompilerGenerated]
	public Dictionary<String, DataModelOffersCooldown> get_showPopupCooldown() { }

	public Dictionary<String, DataModelOffersCooldown> get_showPopupCooldownProto() { }

	[CompilerGenerated]
	public DataModelOffersStarterState get_starterState() { }

	public DataModelOffersStarterState get_starterStateProto() { }

	[CompilerGenerated]
	public Dictionary<String, DateTime> get_startTimeCooldown() { }

	public IDictionary<String, Int64> get_startTimeCooldownProto() { }

	[CompilerGenerated]
	public Dictionary<String, DataModelOffersStatistics> get_statisticAdd() { }

	public Dictionary<String, DataModelOffersStatistics> get_statisticAddProto() { }

	[CompilerGenerated]
	public Dictionary<String, DateTime> get_statisticResets() { }

	public IDictionary<String, Int64> get_statisticResetsProto() { }

	[CompilerGenerated]
	public Dictionary<String, DataModelOffersStatistics> get_statisticSet() { }

	public Dictionary<String, DataModelOffersStatistics> get_statisticSetProto() { }

	[CompilerGenerated]
	public Dictionary<String, DataOffersStateWeight> get_weightModifiers() { }

	public Dictionary<String, DataOffersStateWeight> get_weightModifiersProto() { }

	[CompilerGenerated]
	private void set_activeOffers(List<DataModelOfferActive> value) { }

	public void set_activeOffersProto(List<DataModelOfferActive> value) { }

	[CompilerGenerated]
	private void set_blockOfferGroup(List<String> value) { }

	public void set_blockOfferGroupProto(List<String> value) { }

	[CompilerGenerated]
	private void set_cooldown(Dictionary<String, DataModelOffersCooldown> value) { }

	public void set_cooldownProto(Dictionary<String, DataModelOffersCooldown> value) { }

	[CompilerGenerated]
	private void set_essenseOfferGeneration(List<ResourceType> value) { }

	public void set_essenseOfferGenerationProto(IList<Int32> value) { }

	[CompilerGenerated]
	private void set_offersStats(DataModelOffersStats value) { }

	public void set_offersStatsProto(DataModelOffersStats value) { }

	[CompilerGenerated]
	private void set_removedOffers(List<DataModelOfferInactive> value) { }

	public void set_removedOffersProto(List<DataModelOfferInactive> value) { }

	[CompilerGenerated]
	private void set_scheduledTriggers(List<DataModelOfferTrigger> value) { }

	public void set_scheduledTriggersProto(List<DataModelOfferTrigger> value) { }

	[CompilerGenerated]
	private void set_showPopupCooldown(Dictionary<String, DataModelOffersCooldown> value) { }

	public void set_showPopupCooldownProto(Dictionary<String, DataModelOffersCooldown> value) { }

	[CompilerGenerated]
	private void set_starterState(DataModelOffersStarterState value) { }

	public void set_starterStateProto(DataModelOffersStarterState value) { }

	[CompilerGenerated]
	private void set_startTimeCooldown(Dictionary<String, DateTime> value) { }

	public void set_startTimeCooldownProto(IDictionary<String, Int64> value) { }

	[CompilerGenerated]
	private void set_statisticAdd(Dictionary<String, DataModelOffersStatistics> value) { }

	public void set_statisticAddProto(Dictionary<String, DataModelOffersStatistics> value) { }

	[CompilerGenerated]
	private void set_statisticResets(Dictionary<String, DateTime> value) { }

	public void set_statisticResetsProto(IDictionary<String, Int64> value) { }

	[CompilerGenerated]
	private void set_statisticSet(Dictionary<String, DataModelOffersStatistics> value) { }

	public void set_statisticSetProto(Dictionary<String, DataModelOffersStatistics> value) { }

	[CompilerGenerated]
	private void set_weightModifiers(Dictionary<String, DataOffersStateWeight> value) { }

	public void set_weightModifiersProto(Dictionary<String, DataOffersStateWeight> value) { }

}

