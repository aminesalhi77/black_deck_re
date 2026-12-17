namespace System.Configuration;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
public sealed class SettingsManageabilityAttribute : Attribute
{
	public SettingsManageability Manageability => SettingsManageability.Roaming;

	public SettingsManageabilityAttribute(SettingsManageability manageability)
	{
	}
}
