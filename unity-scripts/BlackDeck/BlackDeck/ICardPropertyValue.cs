using System;
using BlackDeck.Config;

namespace BlackDeck;

public interface ICardPropertyValue
{
	CardPropertyType PropertyType { get; }

	Type ValueType { get; }

	string PropertyName { get; }

	string ValueString { get; }

	T GetValue<T>() where T : notnull;
}
public interface ICardPropertyValue<T> : ICardPropertyValue
{
}
