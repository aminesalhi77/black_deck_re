namespace System.Configuration;

[AttributeUsage(AttributeTargets::Property (128))]
public sealed class NoSettingsVersionUpgradeAttribute : Attribute
{

	public NoSettingsVersionUpgradeAttribute() { }

}

