namespace System.Configuration;

[AttributeUsage(AttributeTargets::Property (128))]
public sealed class ApplicationScopedSettingAttribute : SettingAttribute
{

	public ApplicationScopedSettingAttribute() { }

}

