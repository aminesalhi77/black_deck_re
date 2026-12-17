using System.Collections;

namespace System.Configuration;

public class SettingsPropertyCollection : ICollection, IEnumerable, ICloneable
{
	public int Count => 0;

	public bool IsSynchronized => false;

	public SettingsProperty this[string name] => null;

	public object SyncRoot => null;

	public void Add(SettingsProperty property)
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

	protected virtual void OnAdd(SettingsProperty property)
	{
	}

	protected virtual void OnAddComplete(SettingsProperty property)
	{
	}

	protected virtual void OnClear()
	{
	}

	protected virtual void OnClearComplete()
	{
	}

	protected virtual void OnRemove(SettingsProperty property)
	{
	}

	protected virtual void OnRemoveComplete(SettingsProperty property)
	{
	}

	public void Remove(string name)
	{
	}

	public void SetReadOnly()
	{
	}
}
