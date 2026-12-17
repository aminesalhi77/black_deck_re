using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using ProtoBuf;

namespace BlackDeck.Data;

[Serializable]
[ProtoContract]
public sealed class DataRootModelOffersState : DataRootModelBase, IDataModelOffersState
{
	[JsonProperty("ActiveOffers")]
	public List<DataModelOfferActive> activeOffers;

	[JsonProperty("ScheduledTriggers")]
	public List<DataModelOfferTrigger> scheduledTriggers;

	[JsonProperty("WeightModifiers")]
	public Dictionary<string, DataOffersStateWeight> weightModifiers;

	[JsonProperty("Cooldown")]
	public Dictionary<string, DataModelOffersCooldown> cooldown;

	[JsonProperty("ShowPopupCooldown")]
	public Dictionary<string, DataModelOffersCooldown> showPopupCooldown;

	[JsonProperty("OffersStats")]
	public DataModelOffersStats offersStats;

	[JsonProperty("StarterState")]
	public DataModelOffersStarterState starterState;

	[JsonProperty("StatisticResets")]
	public Dictionary<string, DateTime> statisticResets;

	[JsonProperty("StartTimeCooldown")]
	public Dictionary<string, DateTime> startTimeCooldown;

	[JsonProperty("StatisticSet")]
	public Dictionary<string, DataModelOffersStatistics> statisticSet;

	[JsonProperty("StatisticAdd")]
	public Dictionary<string, DataModelOffersStatistics> statisticAdd;

	[JsonProperty("RemovedOffers")]
	public List<DataModelOfferInactive> removedOffers;

	[JsonProperty("EssenseOfferGeneration")]
	public List<ConfigEnums.ResourceType> essenseOfferGeneration;

	[JsonProperty("BlockOfferGroup")]
	public List<string> blockOfferGroup;

	[JsonProperty("ScheduledAllTriggers")]
	public List<DataModelOfferTrigger> scheduledAllTriggers;

	[ProtoMember(1, Name = "activeOffers")]
	[JsonIgnore]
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

	[ProtoMember(2, Name = "scheduledTriggers")]
	[JsonIgnore]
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

	[JsonIgnore]
	[ProtoMember(3, Name = "weightModifiers")]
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

	[ProtoMember(4, Name = "cooldown")]
	[JsonIgnore]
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

	[ProtoMember(10, Name = "statisticSet")]
	[JsonIgnore]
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

	[ProtoMember(15, Name = "scheduledAllTriggers")]
	[JsonIgnore]
	public List<DataModelOfferTrigger> scheduledAllTriggersProto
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
	IReadOnlyList<IDataOfferActive> IDataModelOffersState.ActiveOffers => null;

	[JsonIgnore]
	IReadOnlyList<IDataOffersStateTriggers> IDataModelOffersState.ScheduledTriggers => null;

	[JsonIgnore]
	IReadOnlyList<IDataOffersStateTriggers> IDataModelOffersState.ScheduledAllTriggers => null;

	[JsonIgnore]
	IReadOnlyDictionary<string, IDataOffersStateWeight> IDataModelOffersState.WeightModifiers => null;

	[JsonIgnore]
	IReadOnlyDictionary<string, IDataOffersStateCooldown> IDataModelOffersState.Cooldown => null;

	[JsonIgnore]
	IReadOnlyDictionary<string, IDataOffersStateCooldown> IDataModelOffersState.ShowPopupCooldown => null;

	[JsonIgnore]
	IDataOffersStateStats IDataModelOffersState.OffersStats => null;

	[JsonIgnore]
	IDataStarterState IDataModelOffersState.StarterState => null;

	[JsonIgnore]
	IReadOnlyDictionary<string, DateTime> IDataModelOffersState.StatisticResets => null;

	[JsonIgnore]
	IReadOnlyDictionary<string, DateTime> IDataModelOffersState.StartTimeCooldown => null;

	[JsonIgnore]
	IReadOnlyList<IDataOfferInactive> IDataModelOffersState.RemovedOffers => null;

	[JsonIgnore]
	IReadOnlyList<IDataOfferBase> IDataModelOffersState.AllOffers => null;

	[JsonIgnore]
	IReadOnlyList<ConfigEnums.ResourceType> IDataModelOffersState.EssenseOfferGeneration => null;
}
