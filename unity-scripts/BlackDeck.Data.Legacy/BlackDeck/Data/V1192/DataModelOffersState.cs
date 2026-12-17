using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelOffersState
{
	[JsonProperty("ActiveOffers")]
	public List<DataModelOfferActive> activeOffers { get; private set; }

	[JsonProperty("ScheduledTriggers")]
	public List<DataModelOfferTrigger> scheduledTriggers { get; private set; }

	[JsonProperty("WeightModifiers")]
	public Dictionary<string, DataOffersStateWeight> weightModifiers { get; private set; }

	[JsonProperty("Cooldown")]
	public Dictionary<string, DataModelOffersCooldown> cooldown { get; private set; }

	[JsonProperty("ShowPopupCooldown")]
	public Dictionary<string, DataModelOffersCooldown> showPopupCooldown { get; private set; }

	[JsonProperty("OffersStats")]
	public DataModelOffersStats offersStats { get; private set; }

	[JsonProperty("StarterState")]
	public DataModelOffersStarterState starterState { get; private set; }

	[JsonProperty("StatisticResets")]
	public Dictionary<string, DateTime> statisticResets { get; private set; }

	[JsonProperty("StartTimeCooldown")]
	public Dictionary<string, DateTime> startTimeCooldown { get; private set; }

	[JsonProperty("StatisticSet")]
	public Dictionary<string, DataModelOffersStatistics> statisticSet { get; private set; }

	[JsonProperty("StatisticAdd")]
	public Dictionary<string, DataModelOffersStatistics> statisticAdd { get; private set; }

	[JsonProperty("RemovedOffers")]
	public List<DataModelOfferInactive> removedOffers { get; private set; }

	[JsonProperty("EssenseOfferGeneration")]
	public List<ConfigEnums.ResourceType> essenseOfferGeneration { get; private set; }

	public DataModelOffersState()
	{
	}

	public DataModelOffersState(IEnumerable<DataModelOfferActive> activeOffers, IEnumerable<DataModelOfferTrigger> scheduledTriggers, Dictionary<string, DataOffersStateWeight> weightModifiers, Dictionary<string, DataModelOffersCooldown> cooldown, Dictionary<string, DataModelOffersCooldown> showPopupCooldown, DataModelOffersStats offersStats, DataModelOffersStarterState starterState, Dictionary<string, DateTime> statisticResets, Dictionary<string, DataModelOffersStatistics> statisticSet, Dictionary<string, DataModelOffersStatistics> statisticAdd, IEnumerable<DataModelOfferInactive> removedOffers, IEnumerable<ConfigEnums.ResourceType> essenseOfferGeneration)
	{
	}
}
