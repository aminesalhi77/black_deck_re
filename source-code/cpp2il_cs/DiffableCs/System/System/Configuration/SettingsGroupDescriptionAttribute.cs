namespace System.Configuration;

[AttributeUsage(AttributeTargets::Class (4))]
public sealed class SettingsGroupDescriptionAttribute : Attribute
{

	public string Description
	{
		 get { } //Length: 56
	}

	public SettingsGroupDescriptionAttribute(string description) { }

	public string get_Description() { }

}

