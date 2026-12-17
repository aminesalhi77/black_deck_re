namespace BlackDeck;

[NullableContext(1)]
public interface IDataAnalyticsEventCustom : IDataEventBase, IEventBase
{

	public string AccrualType
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Dictionary<String, IReadOnlyList`1<IDeckCard>> AddedCards
	{
		 get { } //Length: 0
	}

	public int Amount
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public AnalyticsCurrency Currency
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string CurrencyName
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IDeckChanged DeckChanged
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IReadOnlyList<IDataModelEquipment> Equipments
	{
		 get { } //Length: 0
	}

	public AnalyticsEventType EventType
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IFragmentSummonLoot FragmentSummonLoot
	{
		 get { } //Length: 0
	}

	public bool NeedUpdateUserContext
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public SourceData Source
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int TotalAmount
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string get_AccrualType() { }

	public Dictionary<String, IReadOnlyList`1<IDeckCard>> get_AddedCards() { }

	public int get_Amount() { }

	public AnalyticsCurrency get_Currency() { }

	public string get_CurrencyName() { }

	public IDeckChanged get_DeckChanged() { }

	public IReadOnlyList<IDataModelEquipment> get_Equipments() { }

	public AnalyticsEventType get_EventType() { }

	public IFragmentSummonLoot get_FragmentSummonLoot() { }

	public bool get_NeedUpdateUserContext() { }

	public SourceData get_Source() { }

	public int get_TotalAmount() { }

	public void set_AccrualType(string value) { }

	public void set_Amount(int value) { }

	public void set_Currency(AnalyticsCurrency value) { }

	public void set_CurrencyName(string value) { }

	public void set_DeckChanged(IDeckChanged value) { }

	public void set_EventType(AnalyticsEventType value) { }

	public void set_NeedUpdateUserContext(bool value) { }

	public void set_Source(SourceData value) { }

	public void set_TotalAmount(int value) { }

}

