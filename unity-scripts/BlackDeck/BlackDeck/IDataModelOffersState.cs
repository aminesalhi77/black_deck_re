using System;
using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelOffersState
{
	IReadOnlyList<IDataOfferActive> ActiveOffers { get; }

	IReadOnlyList<IDataOffersStateTriggers> ScheduledTriggers { get; }

	IReadOnlyList<IDataOffersStateTriggers> ScheduledAllTriggers { get; }

	IReadOnlyDictionary<string, IDataOffersStateWeight> WeightModifiers { get; }

	IReadOnlyDictionary<string, IDataOffersStateCooldown> Cooldown { get; }

	IReadOnlyDictionary<string, IDataOffersStateCooldown> ShowPopupCooldown { get; }

	IDataOffersStateStats OffersStats { get; }

	IDataStarterState StarterState { get; }

	IReadOnlyDictionary<string, DateTime> StatisticResets { get; }

	IReadOnlyDictionary<string, DateTime> StartTimeCooldown { get; }

	IReadOnlyList<IDataOfferInactive> RemovedOffers { get; }

	IReadOnlyList<IDataOfferBase> AllOffers { get; }

	IReadOnlyList<ConfigEnums.ResourceType> EssenseOfferGeneration { get; }
}
