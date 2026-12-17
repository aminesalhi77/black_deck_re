using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataModelOffersStateBefore : DataModelBase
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

	[JsonProperty("BlockOfferGroup")]
	public List<string> blockOfferGroup { get; private set; }

	[JsonIgnore]
	[ProtoMember(1, Name = "activeOffers")]
	public List<DataModelOfferActive> activeOffersProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(2, Name = "scheduledTriggers")]
	public List<DataModelOfferTrigger> scheduledTriggersProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(3, Name = "weightModifiers")]
	[JsonIgnore]
	public Dictionary<string, DataOffersStateWeight> weightModifiersProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(4, Name = "cooldown")]
	public Dictionary<string, DataModelOffersCooldown> cooldownProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(5, Name = "showPopupCooldown")]
	public Dictionary<string, DataModelOffersCooldown> showPopupCooldownProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(6, Name = "offersStats")]
	[JsonIgnore]
	public DataModelOffersStats offersStatsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(7, Name = "starterState")]
	[JsonIgnore]
	public DataModelOffersStarterState starterStateProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(8, Name = "statisticResets")]
	[JsonIgnore]
	public IDictionary<string, long> statisticResetsProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(9, Name = "startTimeCooldown")]
	public IDictionary<string, long> startTimeCooldownProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonIgnore]
	[ProtoMember(10, Name = "statisticSet")]
	public Dictionary<string, DataModelOffersStatistics> statisticSetProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(11, Name = "statisticAdd")]
	[JsonIgnore]
	public Dictionary<string, DataModelOffersStatistics> statisticAddProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(12, Name = "removedOffers")]
	[JsonIgnore]
	public List<DataModelOfferInactive> removedOffersProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(13, Name = "essenseOfferGeneration")]
	[JsonIgnore]
	public IList<int> essenseOfferGenerationProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[ProtoMember(14, Name = "blockOfferGroup")]
	[JsonIgnore]
	public List<string> blockOfferGroupProto
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	[JsonConstructor]
	public DataModelOffersStateBefore()
	{
	}
}
