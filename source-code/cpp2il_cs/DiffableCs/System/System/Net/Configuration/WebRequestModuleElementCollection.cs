namespace System.Net.Configuration;

[ConfigurationCollection(typeof(WebRequestModuleElement))]
[DefaultMember("Item")]
public sealed class WebRequestModuleElementCollection : ConfigurationElementCollection
{

	public WebRequestModuleElement Item
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public WebRequestModuleElementCollection() { }

	public void Add(WebRequestModuleElement element) { }

	public void Clear() { }

	protected virtual ConfigurationElement CreateNewElement() { }

	public WebRequestModuleElement get_Item(int index) { }

	public WebRequestModuleElement get_Item(string name) { }

	protected virtual object GetElementKey(ConfigurationElement element) { }

	public int IndexOf(WebRequestModuleElement element) { }

	public void Remove(WebRequestModuleElement element) { }

	public void Remove(string name) { }

	public void RemoveAt(int index) { }

	public void set_Item(int index, WebRequestModuleElement value) { }

	public void set_Item(string name, WebRequestModuleElement value) { }

}

