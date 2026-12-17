namespace System.Configuration;

public class SettingsLoadedEventArgs : EventArgs
{

	public SettingsProvider Provider
	{
		 get { } //Length: 56
	}

	public SettingsLoadedEventArgs(SettingsProvider provider) { }

	public SettingsProvider get_Provider() { }

}

