namespace System.Configuration;

[AttributeUsage(132)]
public sealed class SettingsProviderAttribute : Attribute
{

	public string ProviderTypeName
	{
		 get { } //Length: 56
	}

	public SettingsProviderAttribute(string providerTypeName) { }

	public SettingsProviderAttribute(Type providerType) { }

	public string get_ProviderTypeName() { }

}

