using System.Collections.Specialized;

namespace System.Configuration.Provider;

public abstract class ProviderBase
{
	public virtual void Initialize(string name, NameValueCollection config)
	{
	}
}
