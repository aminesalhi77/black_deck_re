namespace System.Net.Configuration;

public sealed class FtpCachePolicyElement : ConfigurationElement
{

	public RequestCacheLevel PolicyLevel
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public FtpCachePolicyElement() { }

	protected virtual void DeserializeElement(XmlReader reader, bool serializeCollectionKey) { }

	public RequestCacheLevel get_PolicyLevel() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	protected virtual void Reset(ConfigurationElement parentElement) { }

	public void set_PolicyLevel(RequestCacheLevel value) { }

}

