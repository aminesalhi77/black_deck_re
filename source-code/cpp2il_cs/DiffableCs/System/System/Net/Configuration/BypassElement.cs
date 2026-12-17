namespace System.Net.Configuration;

public sealed class BypassElement : ConfigurationElement
{

	public string Address
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public BypassElement() { }

	public BypassElement(string address) { }

	public string get_Address() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public void set_Address(string value) { }

}

