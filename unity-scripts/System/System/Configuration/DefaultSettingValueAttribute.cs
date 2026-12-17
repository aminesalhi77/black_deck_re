namespace System.Configuration;

[AttributeUsage(AttributeTargets.Property)]
public sealed class DefaultSettingValueAttribute : Attribute
{
	public string Value => null;

	public DefaultSettingValueAttribute(string value)
	{
	}
}
