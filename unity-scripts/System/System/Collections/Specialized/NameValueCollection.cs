using System.Runtime.Serialization;

namespace System.Collections.Specialized;

[Serializable]
public class NameValueCollection : NameObjectCollectionBase
{
	private string[] _all;

	private string[] _allKeys;

	public string this[string name]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string this[int index] => null;

	public virtual string[] AllKeys => null;

	public NameValueCollection()
	{
	}

	public NameValueCollection(int capacity)
	{
	}

	public NameValueCollection(int capacity, IEqualityComparer equalityComparer)
	{
	}

	protected NameValueCollection(SerializationInfo info, StreamingContext context)
	{
	}

	protected void InvalidateCachedArrays()
	{
	}

	private static string GetAsOneString(ArrayList list)
	{
		return null;
	}

	private static string[] GetAsStringArray(ArrayList list)
	{
		return null;
	}

	public void Add(NameValueCollection c)
	{
	}

	public virtual void Clear()
	{
	}

	public bool HasKeys()
	{
		return false;
	}

	internal virtual bool InternalHasKeys()
	{
		return false;
	}

	public virtual void Add(string name, string value)
	{
	}

	public virtual string Get(string name)
	{
		return null;
	}

	public virtual string[] GetValues(string name)
	{
		return null;
	}

	public virtual void Set(string name, string value)
	{
	}

	public virtual void Remove(string name)
	{
	}

	public virtual string Get(int index)
	{
		return null;
	}

	public virtual string[] GetValues(int index)
	{
		return null;
	}

	public virtual string GetKey(int index)
	{
		return null;
	}

	internal NameValueCollection(DBNull dummy)
	{
	}
}
