namespace System.Configuration;

[AttributeUsage(AttributeTargets::Class (4))]
public sealed class SettingsGroupNameAttribute : Attribute
{

	public string GroupName
	{
		 get { } //Length: 56
	}

	public SettingsGroupNameAttribute(string groupName) { }

	public string get_GroupName() { }

}

