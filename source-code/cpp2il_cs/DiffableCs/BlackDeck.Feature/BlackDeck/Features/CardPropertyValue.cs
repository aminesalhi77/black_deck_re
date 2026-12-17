namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
internal abstract class CardPropertyValue : ICardPropertyValue
{
	[CompilerGenerated]
	private CardPropertyType <PropertyType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Type <ValueType>k__BackingField; //Field offset: 0x18

	public override string PropertyName
	{
		 get { } //Length: 104
	}

	public override CardPropertyType PropertyType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override string ValueString
	{
		 get { } //Length: 12
	}

	public override Type ValueType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected CardPropertyValue() { }

	public override string get_PropertyName() { }

	[CompilerGenerated]
	public override CardPropertyType get_PropertyType() { }

	public override string get_ValueString() { }

	[CompilerGenerated]
	public override Type get_ValueType() { }

	public abstract T GetValue() { }

	protected abstract string GetValueString() { }

	[CompilerGenerated]
	protected void set_PropertyType(CardPropertyType value) { }

	[CompilerGenerated]
	protected void set_ValueType(Type value) { }

}

