namespace BlackDeck.Features;

[Nullable(0)]
[NullableContext(1)]
internal class CardPropertyValue : CardPropertyValue, ICardPropertyValue<T>, ICardPropertyValue
{
	[CompilerGenerated]
	private readonly T <Value>k__BackingField; //Field offset: 0x0

	public T Value
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CardPropertyValue`1(CardPropertyType propertyType, T value) { }

	[CompilerGenerated]
	public T get_Value() { }

	public virtual T GetValue() { }

	protected virtual string GetValueString() { }

}

