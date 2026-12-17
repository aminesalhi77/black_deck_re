using System.Collections.Generic;

namespace BlackDeck;

public interface IDataAnalyticsEventCustom : IDataEventBase, IEventBase
{
	bool NeedUpdateUserContext { get; set; }

	AnalyticsEventType EventType { get; set; }

	SourceData Source { get; set; }

	AnalyticsCurrency Currency { get; set; }

	int Amount { get; set; }

	int TotalAmount { get; set; }

	string CurrencyName { get; set; }

	string AccrualType { get; set; }

	Dictionary<string, IReadOnlyList<IDeckCard>> AddedCards { get; }

	IDeckChanged DeckChanged { get; set; }

	IReadOnlyList<IDataModelEquipment> Equipments { get; }

	IFragmentSummonLoot FragmentSummonLoot { get; }
}
