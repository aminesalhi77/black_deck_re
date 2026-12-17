namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataModelOffersState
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

	[JsonProperty("ActiveOffers")]
	public private List<DataModelOfferActive> activeOffers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("Cooldown")]
	public private Dictionary<String, DataModelOffersCooldown> cooldown
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("EssenseOfferGeneration")]
	public private List<ResourceType> essenseOfferGeneration
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("OffersStats")]
	public private DataModelOffersStats offersStats
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("RemovedOffers")]
	public private List<DataModelOfferInactive> removedOffers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("ScheduledTriggers")]
	public private List<DataModelOfferTrigger> scheduledTriggers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("ShowPopupCooldown")]
	public private Dictionary<String, DataModelOffersCooldown> showPopupCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("StarterState")]
	public private DataModelOffersStarterState starterState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("StartTimeCooldown")]
	public private Dictionary<String, DateTime> startTimeCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("StatisticAdd")]
	public private Dictionary<String, DataModelOffersStatistics> statisticAdd
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("StatisticResets")]
	public private Dictionary<String, DateTime> statisticResets
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("StatisticSet")]
	public private Dictionary<String, DataModelOffersStatistics> statisticSet
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[JsonProperty("WeightModifiers")]
	public private Dictionary<String, DataOffersStateWeight> weightModifiers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public DataModelOffersState(IEnumerable<DataModelOfferActive> activeOffers, IEnumerable<DataModelOfferTrigger> scheduledTriggers, Dictionary<String, DataOffersStateWeight> weightModifiers, Dictionary<String, DataModelOffersCooldown> cooldown, Dictionary<String, DataModelOffersCooldown> showPopupCooldown, DataModelOffersStats offersStats, DataModelOffersStarterState starterState, Dictionary<String, DateTime> statisticResets, Dictionary<String, DataModelOffersStatistics> statisticSet, Dictionary<String, DataModelOffersStatistics> statisticAdd, IEnumerable<DataModelOfferInactive> removedOffers, IEnumerable<ResourceType> essenseOfferGeneration) { }

	public DataModelOffersState() { }

	[CompilerGenerated]
	public List<DataModelOfferActive> get_activeOffers() { }

	[CompilerGenerated]
	public Dictionary<String, DataModelOffersCooldown> get_cooldown() { }

	[CompilerGenerated]
	public List<ResourceType> get_essenseOfferGeneration() { }

	[CompilerGenerated]
	public DataModelOffersStats get_offersStats() { }

	[CompilerGenerated]
	public List<DataModelOfferInactive> get_removedOffers() { }

	[CompilerGenerated]
	public List<DataModelOfferTrigger> get_scheduledTriggers() { }

	[CompilerGenerated]
	public Dictionary<String, DataModelOffersCooldown> get_showPopupCooldown() { }

	[CompilerGenerated]
	public DataModelOffersStarterState get_starterState() { }

	[CompilerGenerated]
	public Dictionary<String, DateTime> get_startTimeCooldown() { }

	[CompilerGenerated]
	public Dictionary<String, DataModelOffersStatistics> get_statisticAdd() { }

	[CompilerGenerated]
	public Dictionary<String, DateTime> get_statisticResets() { }

	[CompilerGenerated]
	public Dictionary<String, DataModelOffersStatistics> get_statisticSet() { }

	[CompilerGenerated]
	public Dictionary<String, DataOffersStateWeight> get_weightModifiers() { }

	[CompilerGenerated]
	private void set_activeOffers(List<DataModelOfferActive> value) { }

	[CompilerGenerated]
	private void set_cooldown(Dictionary<String, DataModelOffersCooldown> value) { }

	[CompilerGenerated]
	private void set_essenseOfferGeneration(List<ResourceType> value) { }

	[CompilerGenerated]
	private void set_offersStats(DataModelOffersStats value) { }

	[CompilerGenerated]
	private void set_removedOffers(List<DataModelOfferInactive> value) { }

	[CompilerGenerated]
	private void set_scheduledTriggers(List<DataModelOfferTrigger> value) { }

	[CompilerGenerated]
	private void set_showPopupCooldown(Dictionary<String, DataModelOffersCooldown> value) { }

	[CompilerGenerated]
	private void set_starterState(DataModelOffersStarterState value) { }

	[CompilerGenerated]
	private void set_startTimeCooldown(Dictionary<String, DateTime> value) { }

	[CompilerGenerated]
	private void set_statisticAdd(Dictionary<String, DataModelOffersStatistics> value) { }

	[CompilerGenerated]
	private void set_statisticResets(Dictionary<String, DateTime> value) { }

	[CompilerGenerated]
	private void set_statisticSet(Dictionary<String, DataModelOffersStatistics> value) { }

	[CompilerGenerated]
	private void set_weightModifiers(Dictionary<String, DataOffersStateWeight> value) { }

}

