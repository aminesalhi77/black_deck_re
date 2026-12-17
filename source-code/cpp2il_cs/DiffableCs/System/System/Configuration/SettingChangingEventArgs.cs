namespace System.Configuration;

public class SettingChangingEventArgs : CancelEventArgs
{

	public object NewValue
	{
		 get { } //Length: 56
	}

	public string SettingClass
	{
		 get { } //Length: 56
	}

	public string SettingKey
	{
		 get { } //Length: 56
	}

	public string SettingName
	{
		 get { } //Length: 56
	}

	public SettingChangingEventArgs(string settingName, string settingClass, string settingKey, object newValue, bool cancel) { }

	public object get_NewValue() { }

	public string get_SettingClass() { }

	public string get_SettingKey() { }

	public string get_SettingName() { }

}

