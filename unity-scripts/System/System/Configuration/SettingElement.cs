namespace System.Configuration;

public sealed class SettingElement : ConfigurationElement
{
	public string Name
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	protected override ConfigurationPropertyCollection Properties => null;

	public SettingsSerializeAs SerializeAs
	{
		get
		{
			return SettingsSerializeAs.String;
		}
		set
		{
		}
	}

	public SettingValueElement Value
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public SettingElement()
	{
	}

	public SettingElement(string name, SettingsSerializeAs serializeAs)
	{
	}
}
