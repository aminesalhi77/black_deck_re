namespace System.Collections.Specialized;

[DefaultMember("Item")]
internal class CaseSensitiveStringDictionary : StringDictionary
{

	public virtual string Item
	{
		 get { } //Length: 200
		 set { } //Length: 112
	}

	public CaseSensitiveStringDictionary() { }

	public virtual void Add(string key, string value) { }

	public virtual string get_Item(string key) { }

	public virtual void Remove(string key) { }

	public virtual void set_Item(string key, string value) { }

}

