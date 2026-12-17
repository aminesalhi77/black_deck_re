namespace System.Net.Configuration;

[ConfigurationCollection(typeof(BypassElement))]
[DefaultMember("Item")]
public sealed class BypassElementCollection : ConfigurationElementCollection
{

	public BypassElement Item
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	protected virtual bool ThrowOnDuplicate
	{
		 get { } //Length: 56
	}

	public BypassElementCollection() { }

	public void Add(BypassElement element) { }

	public void Clear() { }

	protected virtual ConfigurationElement CreateNewElement() { }

	public BypassElement get_Item(int index) { }

	public BypassElement get_Item(string name) { }

	protected virtual bool get_ThrowOnDuplicate() { }

	protected virtual object GetElementKey(ConfigurationElement element) { }

	public int IndexOf(BypassElement element) { }

	public void Remove(BypassElement element) { }

	public void Remove(string name) { }

	public void RemoveAt(int index) { }

	public void set_Item(int index, BypassElement value) { }

	public void set_Item(string name, BypassElement value) { }

}

