namespace System.Net.Configuration;

public sealed class WebUtilityElement : ConfigurationElement
{

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public UnicodeDecodingConformance UnicodeDecodingConformance
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public UnicodeEncodingConformance UnicodeEncodingConformance
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public WebUtilityElement() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public UnicodeDecodingConformance get_UnicodeDecodingConformance() { }

	public UnicodeEncodingConformance get_UnicodeEncodingConformance() { }

	public void set_UnicodeDecodingConformance(UnicodeDecodingConformance value) { }

	public void set_UnicodeEncodingConformance(UnicodeEncodingConformance value) { }

}

