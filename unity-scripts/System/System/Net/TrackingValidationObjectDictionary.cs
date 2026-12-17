using System.Collections.Generic;
using System.Collections.Specialized;

namespace System.Net;

internal sealed class TrackingValidationObjectDictionary : StringDictionary
{
	internal delegate object ValidateAndParseValue(object valueToValidate);

	private readonly Dictionary<string, ValidateAndParseValue> _validators;

	private Dictionary<string, object> _internalObjects;

	internal bool IsChanged { get; set; }

	public override string this[string key]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal TrackingValidationObjectDictionary(Dictionary<string, ValidateAndParseValue> validators)
	{
	}

	private void PersistValue(string key, string value, bool addValue)
	{
	}

	internal object InternalGet(string key)
	{
		return null;
	}

	internal void InternalSet(string key, object value)
	{
	}

	public override void Add(string key, string value)
	{
	}

	public override void Clear()
	{
	}

	public override void Remove(string key)
	{
	}
}
