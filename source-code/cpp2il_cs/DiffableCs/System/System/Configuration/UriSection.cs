namespace System.Configuration;

public sealed class UriSection : ConfigurationSection
{

	public IdnElement Idn
	{
		 get { } //Length: 56
	}

	public IriParsingElement IriParsing
	{
		 get { } //Length: 56
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public SchemeSettingElementCollection SchemeSettings
	{
		 get { } //Length: 56
	}

	public UriSection() { }

	public IdnElement get_Idn() { }

	public IriParsingElement get_IriParsing() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public SchemeSettingElementCollection get_SchemeSettings() { }

}

