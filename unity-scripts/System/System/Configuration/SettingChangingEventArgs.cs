using System.ComponentModel;

namespace System.Configuration;

public class SettingChangingEventArgs : CancelEventArgs
{
	public object NewValue => null;

	public string SettingClass => null;

	public string SettingKey => null;

	public string SettingName => null;

	public SettingChangingEventArgs(string settingName, string settingClass, string settingKey, object newValue, bool cancel)
	{
	}
}
