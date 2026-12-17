namespace System.Configuration;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
public sealed class SpecialSettingAttribute : Attribute
{
	public SpecialSetting SpecialSetting => SpecialSetting.ConnectionString;

	public SpecialSettingAttribute(SpecialSetting specialSetting)
	{
	}
}
