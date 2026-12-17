namespace System.Collections.Specialized;

[Serializable]
public class StringDictionary : IEnumerable
{
	internal Hashtable contents;

	public virtual string this[string key]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual void Add(string key, string value)
	{
	}

	public virtual void Clear()
	{
	}

	public virtual IEnumerator GetEnumerator()
	{
		return null;
	}

	public virtual void Remove(string key)
	{
	}
}
