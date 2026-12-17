using System;
using System.Collections.Generic;

namespace BlackDeck.Data;

[Serializable]
public class DataEventAnalyticsCustom : IDataAnalyticsEventCustom, IDataEventBase, IEventBase, IHasSourceData
{
	public List<DataModelEquipment> Equipment;

	public bool NeedUpdateUserContext { get; set; }

	public AnalyticsEventType EventType { get; set; }

	public SourceData Source { get; set; }

	public AnalyticsCurrency Currency { get; set; }

	public int Amount { get; set; }

	public int TotalAmount { get; set; }

	public string CurrencyName { get; set; }

	public string AccrualType { get; set; }

	public Dictionary<string, IReadOnlyList<IDeckCard>> AddedCards { get; }

	public IDeckChanged DeckChanged { get; set; }

	public IReadOnlyList<IDataModelEquipment> Equipments => null;

	public IFragmentSummonLoot FragmentSummonLoot { get; set; }

	public DataEventAnalyticsCustom()
	{
	}

	public DataEventAnalyticsCustom(DataEventAnalyticsCustom value)
	{
	}
}
