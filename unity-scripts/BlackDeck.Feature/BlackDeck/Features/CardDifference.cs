using System;
using BlackDeck.Config;

namespace BlackDeck.Features;

internal abstract class CardDifference : ICardDifference
{
	public CardPropertyType PropertyType { get; protected set; }

	public Type ValueType { get; protected set; }

	public ICardPropertyValue FirstValue { get; protected set; }

	public ICardPropertyValue SecondValue { get; protected set; }

	public string PropertyName => null;

	public string DifferenceString => null;

	public int DifferenceSign => 0;

	public abstract T GetDifference<T>() where T : notnull;

	protected abstract int GetDifferenceSign();

	protected abstract string GetDifferenceString();

	public ICardPropertyValue GetFirstValue()
	{
		return null;
	}

	public ICardPropertyValue<T> GetFirstValue<T>() where T : notnull
	{
		return null;
	}

	public ICardPropertyValue GetSecondValue()
	{
		return null;
	}

	public ICardPropertyValue<T> GetSecondValue<T>() where T : notnull
	{
		return null;
	}
}
internal class CardDifference<T> : CardDifference where T : notnull
{
	public CardDifference(CardPropertyType propertyType, T firstValue, T secondValue)
	{
	}

	public override T GetDifference<T>()
	{
		return default;
	}

	protected override string GetDifferenceString()
	{
		return null;
	}

	protected override int GetDifferenceSign()
	{
		return 0;
	}
}
