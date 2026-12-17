namespace System.Configuration;

public class SettingsLoadedEventArgs : EventArgs
{
	public SettingsProvider Provider => null;

	public SettingsLoadedEventArgs(SettingsProvider provider)
	{
	}
}
