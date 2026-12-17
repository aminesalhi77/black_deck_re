namespace System.Configuration;

public sealed class ClientSettingsSection : ConfigurationSection
{
	protected override ConfigurationPropertyCollection Properties => null;

	public SettingElementCollection Settings => null;
}
