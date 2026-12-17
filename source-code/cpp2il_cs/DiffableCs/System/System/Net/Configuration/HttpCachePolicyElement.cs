namespace System.Net.Configuration;

public sealed class HttpCachePolicyElement : ConfigurationElement
{

	public TimeSpan MaximumAge
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public TimeSpan MaximumStale
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public TimeSpan MinimumFresh
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	public HttpRequestCacheLevel PolicyLevel
	{
		 get { } //Length: 56
		 set { } //Length: 56
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 56
	}

	public HttpCachePolicyElement() { }

	protected virtual void DeserializeElement(XmlReader reader, bool serializeCollectionKey) { }

	public TimeSpan get_MaximumAge() { }

	public TimeSpan get_MaximumStale() { }

	public TimeSpan get_MinimumFresh() { }

	public HttpRequestCacheLevel get_PolicyLevel() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	protected virtual void Reset(ConfigurationElement parentElement) { }

	public void set_MaximumAge(TimeSpan value) { }

	public void set_MaximumStale(TimeSpan value) { }

	public void set_MinimumFresh(TimeSpan value) { }

	public void set_PolicyLevel(HttpRequestCacheLevel value) { }

}

