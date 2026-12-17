namespace System.Net.Configuration;

public sealed class WebRequestModulesSection : ConfigurationSection
{

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public WebRequestModuleElementCollection WebRequestModules
	{
		 get { } //Length: 56
	}

	public WebRequestModulesSection() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public WebRequestModuleElementCollection get_WebRequestModules() { }

	protected virtual void InitializeDefault() { }

	protected virtual void PostDeserialize() { }

}

