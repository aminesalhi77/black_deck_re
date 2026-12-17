namespace System.Net.Configuration;

public sealed class DefaultProxySection : ConfigurationSection
{

	public BypassElementCollection BypassList
	{
		 get { } //Length: 56
	}

	public bool Enabled
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public ModuleElement Module
	{
		 get { } //Length: 56
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public ProxyElement Proxy
	{
		 get { } //Length: 56
	}

	public bool UseDefaultCredentials
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public DefaultProxySection() { }

	public BypassElementCollection get_BypassList() { }

	public bool get_Enabled() { }

	public ModuleElement get_Module() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public ProxyElement get_Proxy() { }

	public bool get_UseDefaultCredentials() { }

	protected virtual void PostDeserialize() { }

	protected virtual void Reset(ConfigurationElement parentElement) { }

	public void set_Enabled(bool value) { }

	public void set_UseDefaultCredentials(bool value) { }

}

