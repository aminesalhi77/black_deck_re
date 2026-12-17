namespace System.Configuration;

public abstract class SettingsBase
{
	public virtual SettingsContext Context => null;

	public bool IsSynchronized => false;

	public virtual object this[string propertyName]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual SettingsPropertyCollection Properties => null;

	public virtual SettingsPropertyValueCollection PropertyValues => null;

	public virtual SettingsProviderCollection Providers => null;

	public void Initialize(SettingsContext context, SettingsPropertyCollection properties, SettingsProviderCollection providers)
	{
	}

	public virtual void Save()
	{
	}

	public static SettingsBase Synchronized(SettingsBase settingsBase)
	{
		return null;
	}
}
