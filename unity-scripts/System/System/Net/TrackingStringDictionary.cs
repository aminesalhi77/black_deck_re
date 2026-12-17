using System.Collections.Specialized;

namespace System.Net;

internal sealed class TrackingStringDictionary : StringDictionary
{
	private readonly bool _isReadOnly;

	private bool _isChanged;

	internal bool IsChanged
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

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

	internal TrackingStringDictionary()
	{
	}

	internal TrackingStringDictionary(bool isReadOnly)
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
