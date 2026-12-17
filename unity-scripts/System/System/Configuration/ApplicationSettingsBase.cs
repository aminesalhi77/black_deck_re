using System.ComponentModel;

namespace System.Configuration;

public abstract class ApplicationSettingsBase : SettingsBase, INotifyPropertyChanged
{
	public override SettingsContext Context => null;

	public override object this[string propertyName]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override SettingsPropertyCollection Properties => null;

	public override SettingsPropertyValueCollection PropertyValues => null;

	public override SettingsProviderCollection Providers => null;

	public string SettingsKey
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public event PropertyChangedEventHandler PropertyChanged
	{
		add
		{
		}
		remove
		{
		}
	}

	public event SettingChangingEventHandler SettingChanging
	{
		add
		{
		}
		remove
		{
		}
	}

	public event SettingsLoadedEventHandler SettingsLoaded
	{
		add
		{
		}
		remove
		{
		}
	}

	public event SettingsSavingEventHandler SettingsSaving
	{
		add
		{
		}
		remove
		{
		}
	}

	protected ApplicationSettingsBase()
	{
	}

	protected ApplicationSettingsBase(IComponent owner)
	{
	}

	protected ApplicationSettingsBase(IComponent owner, string settingsKey)
	{
	}

	protected ApplicationSettingsBase(string settingsKey)
	{
	}

	public object GetPreviousVersion(string propertyName)
	{
		return null;
	}

	protected virtual void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
	}

	protected virtual void OnSettingChanging(object sender, SettingChangingEventArgs e)
	{
	}

	protected virtual void OnSettingsLoaded(object sender, SettingsLoadedEventArgs e)
	{
	}

	protected virtual void OnSettingsSaving(object sender, CancelEventArgs e)
	{
	}

	public void Reload()
	{
	}

	public void Reset()
	{
	}

	public override void Save()
	{
	}

	public virtual void Upgrade()
	{
	}
}
