namespace System.Configuration;

[AttributeUsage(AttributeTargets::Property (128))]
public sealed class DefaultSettingValueAttribute : Attribute
{

	public string Value
	{
		 get { } //Length: 56
	}

	public DefaultSettingValueAttribute(string value) { }

	public string get_Value() { }

}

