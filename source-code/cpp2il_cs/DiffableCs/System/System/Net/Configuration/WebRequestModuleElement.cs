namespace System.Net.Configuration;

public sealed class WebRequestModuleElement : ConfigurationElement
{

	public string Prefix
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public Type Type
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public WebRequestModuleElement() { }

	public WebRequestModuleElement(string prefix, string type) { }

	public WebRequestModuleElement(string prefix, Type type) { }

	public string get_Prefix() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public Type get_Type() { }

	public void set_Prefix(string value) { }

	public void set_Type(Type value) { }

}

