namespace System.Net.Configuration;

public sealed class RequestCachingSection : ConfigurationSection
{

	public FtpCachePolicyElement DefaultFtpCachePolicy
	{
		 get { } //Length: 56
	}

	public HttpCachePolicyElement DefaultHttpCachePolicy
	{
		 get { } //Length: 56
	}

	public RequestCacheLevel DefaultPolicyLevel
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public bool DisableAllCaching
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public bool IsPrivateCache
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public TimeSpan UnspecifiedMaximumAge
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public RequestCachingSection() { }

	protected virtual void DeserializeElement(XmlReader reader, bool serializeCollectionKey) { }

	public FtpCachePolicyElement get_DefaultFtpCachePolicy() { }

	public HttpCachePolicyElement get_DefaultHttpCachePolicy() { }

	public RequestCacheLevel get_DefaultPolicyLevel() { }

	public bool get_DisableAllCaching() { }

	public bool get_IsPrivateCache() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public TimeSpan get_UnspecifiedMaximumAge() { }

	protected virtual void PostDeserialize() { }

	public void set_DefaultPolicyLevel(RequestCacheLevel value) { }

	public void set_DisableAllCaching(bool value) { }

	public void set_IsPrivateCache(bool value) { }

	public void set_UnspecifiedMaximumAge(TimeSpan value) { }

}

