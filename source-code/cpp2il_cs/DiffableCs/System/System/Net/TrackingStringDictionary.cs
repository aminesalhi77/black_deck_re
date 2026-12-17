namespace System.Net;

[DefaultMember("Item")]
internal sealed class TrackingStringDictionary : StringDictionary
{
	private readonly bool _isReadOnly; //Field offset: 0x18
	private bool _isChanged; //Field offset: 0x19

	internal bool IsChanged
	{
		internal get { } //Length: 8
		internal set { } //Length: 12
	}

	public virtual string Item
	{
		 get { } //Length: 8
		 set { } //Length: 112
	}

	internal TrackingStringDictionary() { }

	internal TrackingStringDictionary(bool isReadOnly) { }

	public virtual void Add(string key, string value) { }

	public virtual void Clear() { }

	internal bool get_IsChanged() { }

	public virtual string get_Item(string key) { }

	public virtual void Remove(string key) { }

	internal void set_IsChanged(bool value) { }

	public virtual void set_Item(string key, string value) { }

}

