namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
internal class EquipmentComparisonResult : IEquipmentComparisonResult
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public CardPropertyType property; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

		[NullableContext(0)]
		internal bool <HasDifference>b__0(CardDifference d) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public CardPropertyType property; //Field offset: 0x10

		public <>c__DisplayClass15_0() { }

		[NullableContext(0)]
		internal bool <GetDifference>b__0(CardDifference d) { }

	}

	[CompilerGenerated]
	private IDataModelEquipment <FirstEquipment>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IDataModelEquipment <SecondEquipment>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private List<CardDifference> <Differences>k__BackingField; //Field offset: 0x20

	private override IReadOnlyList<ICardDifference> BlackDeck.IEquipmentComparisonResult.Differences
	{
		private get { } //Length: 8
	}

	public List<CardDifference> Differences
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override IDataModelEquipment FirstEquipment
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override IDataModelEquipment SecondEquipment
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public EquipmentComparisonResult(IDataModelEquipment firstEquipment, IDataModelEquipment secondEquipment, List<CardDifference> differences) { }

	private override IReadOnlyList<ICardDifference> BlackDeck.IEquipmentComparisonResult.get_Differences() { }

	[CompilerGenerated]
	public List<CardDifference> get_Differences() { }

	[CompilerGenerated]
	public override IDataModelEquipment get_FirstEquipment() { }

	[CompilerGenerated]
	public override IDataModelEquipment get_SecondEquipment() { }

	public override ICardDifference GetDifference(CardPropertyType property) { }

	public override bool HasDifference(CardPropertyType property) { }

	[CompilerGenerated]
	public void set_Differences(List<CardDifference> value) { }

	[CompilerGenerated]
	public void set_FirstEquipment(IDataModelEquipment value) { }

	[CompilerGenerated]
	public void set_SecondEquipment(IDataModelEquipment value) { }

}

