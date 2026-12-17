namespace System.Configuration;

[AttributeUsage(AttributeTargets::Property (128))]
public sealed class UserScopedSettingAttribute : SettingAttribute
{

	public UserScopedSettingAttribute() { }

}

