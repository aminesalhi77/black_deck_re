namespace System.Configuration;

public interface IApplicationSettingsProvider
{

	public SettingsPropertyValue GetPreviousVersion(SettingsContext context, SettingsProperty property) { }

	public void Reset(SettingsContext context) { }

	public void Upgrade(SettingsContext context, SettingsPropertyCollection properties) { }

}

