namespace System.Net.Configuration;

public sealed class AuthenticationModuleElement : ConfigurationElement
{

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public string Type
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public AuthenticationModuleElement() { }

	public AuthenticationModuleElement(string typeName) { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public string get_Type() { }

	public void set_Type(string value) { }

}

