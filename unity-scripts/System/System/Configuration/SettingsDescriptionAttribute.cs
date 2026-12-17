namespace System.Configuration;

[AttributeUsage(AttributeTargets.Property)]
public sealed class SettingsDescriptionAttribute : Attribute
{
	public string Description => null;

	public SettingsDescriptionAttribute(string description)
	{
	}
}
