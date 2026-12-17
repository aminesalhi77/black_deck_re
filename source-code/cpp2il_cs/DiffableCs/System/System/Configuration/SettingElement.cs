namespace System.Configuration;

public sealed class SettingElement : ConfigurationElement
{

	public string Name
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public SettingsSerializeAs SerializeAs
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public SettingValueElement Value
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public SettingElement() { }

	public SettingElement(string name, SettingsSerializeAs serializeAs) { }

	public string get_Name() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public SettingsSerializeAs get_SerializeAs() { }

	public SettingValueElement get_Value() { }

	public void set_Name(string value) { }

	public void set_SerializeAs(SettingsSerializeAs value) { }

	public void set_Value(SettingValueElement value) { }

}

