namespace System.Configuration;

public abstract class SettingsProvider : ProviderBase
{

	public abstract string ApplicationName
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	protected SettingsProvider() { }

	public abstract string get_ApplicationName() { }

	public abstract SettingsPropertyValueCollection GetPropertyValues(SettingsContext context, SettingsPropertyCollection collection) { }

	public abstract void set_ApplicationName(string value) { }

	public abstract void SetPropertyValues(SettingsContext context, SettingsPropertyValueCollection collection) { }

}

