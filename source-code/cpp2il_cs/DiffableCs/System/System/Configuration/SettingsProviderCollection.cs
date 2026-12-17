namespace System.Configuration;

[DefaultMember("Item")]
public class SettingsProviderCollection : ProviderCollection
{

	public SettingsProvider Item
	{
		 get { } //Length: 56
	}

	public SettingsProviderCollection() { }

	public virtual void Add(ProviderBase provider) { }

	public SettingsProvider get_Item(string name) { }

}

