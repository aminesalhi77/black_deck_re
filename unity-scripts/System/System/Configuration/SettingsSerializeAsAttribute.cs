namespace System.Configuration;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
public sealed class SettingsSerializeAsAttribute : Attribute
{
	public SettingsSerializeAs SerializeAs => SettingsSerializeAs.String;

	public SettingsSerializeAsAttribute(SettingsSerializeAs serializeAs)
	{
	}
}
