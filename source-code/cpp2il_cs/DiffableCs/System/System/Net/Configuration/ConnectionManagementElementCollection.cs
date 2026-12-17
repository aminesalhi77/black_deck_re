namespace System.Net.Configuration;

[ConfigurationCollection(typeof(ConnectionManagementElement))]
[DefaultMember("Item")]
public sealed class ConnectionManagementElementCollection : ConfigurationElementCollection
{

	public ConnectionManagementElement Item
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public ConnectionManagementElementCollection() { }

	public void Add(ConnectionManagementElement element) { }

	public void Clear() { }

	protected virtual ConfigurationElement CreateNewElement() { }

	public ConnectionManagementElement get_Item(int index) { }

	public ConnectionManagementElement get_Item(string name) { }

	protected virtual object GetElementKey(ConfigurationElement element) { }

	public int IndexOf(ConnectionManagementElement element) { }

	public void Remove(ConnectionManagementElement element) { }

	public void Remove(string name) { }

	public void RemoveAt(int index) { }

	public void set_Item(int index, ConnectionManagementElement value) { }

	public void set_Item(string name, ConnectionManagementElement value) { }

}

