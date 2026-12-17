namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelOffersState
{

	public IReadOnlyList<IDataOfferActive> ActiveOffers
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataOfferBase> AllOffers
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, IDataOffersStateCooldown> Cooldown
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ResourceType> EssenseOfferGeneration
	{
		 get { } //Length: 0
	}

	public IDataOffersStateStats OffersStats
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataOfferInactive> RemovedOffers
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataOffersStateTriggers> ScheduledAllTriggers
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataOffersStateTriggers> ScheduledTriggers
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, IDataOffersStateCooldown> ShowPopupCooldown
	{
		 get { } //Length: 0
	}

	public IDataStarterState StarterState
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, DateTime> StartTimeCooldown
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, DateTime> StatisticResets
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, IDataOffersStateWeight> WeightModifiers
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataOfferActive> get_ActiveOffers() { }

	public IReadOnlyList<IDataOfferBase> get_AllOffers() { }

	public IReadOnlyDictionary<String, IDataOffersStateCooldown> get_Cooldown() { }

	public IReadOnlyList<ResourceType> get_EssenseOfferGeneration() { }

	public IDataOffersStateStats get_OffersStats() { }

	public IReadOnlyList<IDataOfferInactive> get_RemovedOffers() { }

	public IReadOnlyList<IDataOffersStateTriggers> get_ScheduledAllTriggers() { }

	public IReadOnlyList<IDataOffersStateTriggers> get_ScheduledTriggers() { }

	public IReadOnlyDictionary<String, IDataOffersStateCooldown> get_ShowPopupCooldown() { }

	public IDataStarterState get_StarterState() { }

	public IReadOnlyDictionary<String, DateTime> get_StartTimeCooldown() { }

	public IReadOnlyDictionary<String, DateTime> get_StatisticResets() { }

	public IReadOnlyDictionary<String, IDataOffersStateWeight> get_WeightModifiers() { }

}

