namespace System.Net.Configuration;

public sealed class NetSectionGroup : ConfigurationSectionGroup
{

	public AuthenticationModulesSection AuthenticationModules
	{
		 get { } //Length: 56
	}

	public ConnectionManagementSection ConnectionManagement
	{
		 get { } //Length: 56
	}

	public DefaultProxySection DefaultProxy
	{
		 get { } //Length: 56
	}

	public MailSettingsSectionGroup MailSettings
	{
		 get { } //Length: 56
	}

	public RequestCachingSection RequestCaching
	{
		 get { } //Length: 56
	}

	public SettingsSection Settings
	{
		 get { } //Length: 56
	}

	public WebRequestModulesSection WebRequestModules
	{
		 get { } //Length: 56
	}

	public NetSectionGroup() { }

	public AuthenticationModulesSection get_AuthenticationModules() { }

	public ConnectionManagementSection get_ConnectionManagement() { }

	public DefaultProxySection get_DefaultProxy() { }

	public MailSettingsSectionGroup get_MailSettings() { }

	public RequestCachingSection get_RequestCaching() { }

	public SettingsSection get_Settings() { }

	public WebRequestModulesSection get_WebRequestModules() { }

	public static NetSectionGroup GetSectionGroup(Configuration config) { }

}

