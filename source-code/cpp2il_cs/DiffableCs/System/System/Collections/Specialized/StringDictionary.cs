namespace System.Collections.Specialized;

[DefaultMember("Item")]
public class StringDictionary : IEnumerable
{
	internal Hashtable contents; //Field offset: 0x10

	public override string Item
	{
		 get { } //Length: 216
		 set { } //Length: 148
	}

	public StringDictionary() { }

	public override void Add(string key, string value) { }

	public override void Clear() { }

	public override string get_Item(string key) { }

	public override IEnumerator GetEnumerator() { }

	public override void Remove(string key) { }

	public override void set_Item(string key, string value) { }

}

