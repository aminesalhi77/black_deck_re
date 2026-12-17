namespace System.Configuration;

public interface IPersistComponentSettings
{

	public bool SaveSettings
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string SettingsKey
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool get_SaveSettings() { }

	public string get_SettingsKey() { }

	public void LoadComponentSettings() { }

	public void ResetComponentSettings() { }

	public void SaveComponentSettings() { }

	public void set_SaveSettings(bool value) { }

	public void set_SettingsKey(string value) { }

}

