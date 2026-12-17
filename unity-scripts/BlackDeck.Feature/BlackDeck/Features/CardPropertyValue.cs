using System;
using BlackDeck.Config;

namespace BlackDeck.Features;

internal abstract class CardPropertyValue : ICardPropertyValue
{
	public CardPropertyType PropertyType { get; protected set; }

	public string PropertyName => null;

	public Type ValueType { get; protected set; }

	public string ValueString => null;

	public abstract T GetValue<T>() where T : notnull;

	protected abstract string GetValueString();
}
internal class CardPropertyValue<T> : CardPropertyValue, ICardPropertyValue<T>, ICardPropertyValue where T : notnull
{
	public T Value { get; }

	public CardPropertyValue(CardPropertyType propertyType, T value)
	{
	}

	public override T GetValue<T>()
	{
		return default;
	}

	protected override string GetValueString()
	{
		return null;
	}
}
