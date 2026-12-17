namespace System.Net.Configuration;

[ConfigurationCollection(typeof(AuthenticationModuleElement))]
[DefaultMember("Item")]
public sealed class AuthenticationModuleElementCollection : ConfigurationElementCollection
{

	public AuthenticationModuleElement Item
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public AuthenticationModuleElementCollection() { }

	public void Add(AuthenticationModuleElement element) { }

	public void Clear() { }

	protected virtual ConfigurationElement CreateNewElement() { }

	public AuthenticationModuleElement get_Item(int index) { }

	public AuthenticationModuleElement get_Item(string name) { }

	protected virtual object GetElementKey(ConfigurationElement element) { }

	public int IndexOf(AuthenticationModuleElement element) { }

	public void Remove(AuthenticationModuleElement element) { }

	public void Remove(string name) { }

	public void RemoveAt(int index) { }

	public void set_Item(int index, AuthenticationModuleElement value) { }

	public void set_Item(string name, AuthenticationModuleElement value) { }

}

