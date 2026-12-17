using System.Collections;

namespace System.Configuration;

public class SettingsPropertyValueCollection : ICollection, IEnumerable, ICloneable
{
	public int Count => 0;

	public bool IsSynchronized => false;

	public SettingsPropertyValue this[string name] => null;

	public object SyncRoot => null;

	public void Add(SettingsPropertyValue property)
	{
	}

	public void Clear()
	{
	}

	public object Clone()
	{
		return null;
	}

	public void CopyTo(Array array, int index)
	{
	}

	public IEnumerator GetEnumerator()
	{
		return null;
	}

	public void Remove(string name)
	{
	}

	public void SetReadOnly()
	{
	}
}
