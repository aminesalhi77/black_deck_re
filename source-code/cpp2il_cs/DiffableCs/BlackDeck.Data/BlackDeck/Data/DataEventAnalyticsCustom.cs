namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataEventAnalyticsCustom : IDataAnalyticsEventCustom, IDataEventBase, IEventBase, IHasSourceData
{
	[CompilerGenerated]
	private bool <NeedUpdateUserContext>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private AnalyticsEventType <EventType>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private SourceData <Source>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private AnalyticsCurrency <Currency>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <Amount>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private int <TotalAmount>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <CurrencyName>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <AccrualType>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Dictionary<String, IReadOnlyList`1<IDeckCard>> <AddedCards>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private IDeckChanged <DeckChanged>k__BackingField; //Field offset: 0x50
	public List<DataModelEquipment> Equipment; //Field offset: 0x58
	[CompilerGenerated]
	private IFragmentSummonLoot <FragmentSummonLoot>k__BackingField; //Field offset: 0x60

	public override string AccrualType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override Dictionary<String, IReadOnlyList`1<IDeckCard>> AddedCards
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int Amount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override AnalyticsCurrency Currency
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override string CurrencyName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override IDeckChanged DeckChanged
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override IReadOnlyList<IDataModelEquipment> Equipments
	{
		 get { } //Length: 8
	}

	public override AnalyticsEventType EventType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override IFragmentSummonLoot FragmentSummonLoot
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override bool NeedUpdateUserContext
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public override SourceData Source
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public override int TotalAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DataEventAnalyticsCustom(DataEventAnalyticsCustom value) { }

	public DataEventAnalyticsCustom() { }

	[CompilerGenerated]
	public override string get_AccrualType() { }

	[CompilerGenerated]
	public override Dictionary<String, IReadOnlyList`1<IDeckCard>> get_AddedCards() { }

	[CompilerGenerated]
	public override int get_Amount() { }

	[CompilerGenerated]
	public override AnalyticsCurrency get_Currency() { }

	[CompilerGenerated]
	public override string get_CurrencyName() { }

	[CompilerGenerated]
	public override IDeckChanged get_DeckChanged() { }

	public override IReadOnlyList<IDataModelEquipment> get_Equipments() { }

	[CompilerGenerated]
	public override AnalyticsEventType get_EventType() { }

	[CompilerGenerated]
	public override IFragmentSummonLoot get_FragmentSummonLoot() { }

	[CompilerGenerated]
	public override bool get_NeedUpdateUserContext() { }

	[CompilerGenerated]
	public override SourceData get_Source() { }

	[CompilerGenerated]
	public override int get_TotalAmount() { }

	[CompilerGenerated]
	public override void set_AccrualType(string value) { }

	[CompilerGenerated]
	public override void set_Amount(int value) { }

	[CompilerGenerated]
	public override void set_Currency(AnalyticsCurrency value) { }

	[CompilerGenerated]
	public override void set_CurrencyName(string value) { }

	[CompilerGenerated]
	public override void set_DeckChanged(IDeckChanged value) { }

	[CompilerGenerated]
	public override void set_EventType(AnalyticsEventType value) { }

	[CompilerGenerated]
	public void set_FragmentSummonLoot(IFragmentSummonLoot value) { }

	[CompilerGenerated]
	public override void set_NeedUpdateUserContext(bool value) { }

	[CompilerGenerated]
	public override void set_Source(SourceData value) { }

	[CompilerGenerated]
	public override void set_TotalAmount(int value) { }

}

