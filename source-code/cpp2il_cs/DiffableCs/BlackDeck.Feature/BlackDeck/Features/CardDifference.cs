namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
internal abstract class CardDifference : ICardDifference
{
	[CompilerGenerated]
	private CardPropertyType <PropertyType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Type <ValueType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ICardPropertyValue <FirstValue>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private ICardPropertyValue <SecondValue>k__BackingField; //Field offset: 0x28

	public override int DifferenceSign
	{
		 get { } //Length: 16
	}

	public override string DifferenceString
	{
		 get { } //Length: 16
	}

	public ICardPropertyValue FirstValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override string PropertyName
	{
		 get { } //Length: 164
	}

	public override CardPropertyType PropertyType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ICardPropertyValue SecondValue
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override Type ValueType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected CardDifference() { }

	public override int get_DifferenceSign() { }

	public override string get_DifferenceString() { }

	[CompilerGenerated]
	public ICardPropertyValue get_FirstValue() { }

	public override string get_PropertyName() { }

	[CompilerGenerated]
	public override CardPropertyType get_PropertyType() { }

	[CompilerGenerated]
	public ICardPropertyValue get_SecondValue() { }

	[CompilerGenerated]
	public override Type get_ValueType() { }

	public abstract T GetDifference() { }

	protected abstract int GetDifferenceSign() { }

	protected abstract string GetDifferenceString() { }

	public override ICardPropertyValue GetFirstValue() { }

	public override ICardPropertyValue<T> GetFirstValue() { }

	public override ICardPropertyValue<T> GetSecondValue() { }

	public override ICardPropertyValue GetSecondValue() { }

	[CompilerGenerated]
	protected void set_FirstValue(ICardPropertyValue value) { }

	[CompilerGenerated]
	protected void set_PropertyType(CardPropertyType value) { }

	[CompilerGenerated]
	protected void set_SecondValue(ICardPropertyValue value) { }

	[CompilerGenerated]
	protected void set_ValueType(Type value) { }

}

