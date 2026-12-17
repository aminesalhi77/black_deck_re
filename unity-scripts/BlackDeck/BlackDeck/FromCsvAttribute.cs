using System;

namespace BlackDeck;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class FromCsvAttribute : Attribute
{
	public string FieldName;

	public FromCsvAttribute(string fieldName)
	{
	}

	public FromCsvAttribute()
	{
	}
}
