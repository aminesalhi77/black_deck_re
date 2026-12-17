using System;
using BlackDeck.Config;

namespace BlackDeck;

public interface ICardDifference
{
	CardPropertyType PropertyType { get; }

	Type ValueType { get; }

	string PropertyName { get; }

	string DifferenceString { get; }

	int DifferenceSign { get; }

	ICardPropertyValue GetFirstValue();

	ICardPropertyValue<T> GetFirstValue<T>() where T : notnull;

	ICardPropertyValue GetSecondValue();

	ICardPropertyValue<T> GetSecondValue<T>() where T : notnull;

	T GetDifference<T>() where T : notnull;
}
