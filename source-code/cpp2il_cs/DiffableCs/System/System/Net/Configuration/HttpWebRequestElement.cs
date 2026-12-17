namespace System.Net.Configuration;

public sealed class HttpWebRequestElement : ConfigurationElement
{

	public int MaximumErrorResponseLength
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public int MaximumResponseHeadersLength
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public int MaximumUnauthorizedUploadLength
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public bool UseUnsafeHeaderParsing
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public HttpWebRequestElement() { }

	public int get_MaximumErrorResponseLength() { }

	public int get_MaximumResponseHeadersLength() { }

	public int get_MaximumUnauthorizedUploadLength() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public bool get_UseUnsafeHeaderParsing() { }

	protected virtual void PostDeserialize() { }

	public void set_MaximumErrorResponseLength(int value) { }

	public void set_MaximumResponseHeadersLength(int value) { }

	public void set_MaximumUnauthorizedUploadLength(int value) { }

	public void set_UseUnsafeHeaderParsing(bool value) { }

}

