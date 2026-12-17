using System.Reflection;

namespace System.Configuration.Provider;

[DefaultMember("Item")]
public class ProviderCollection
{
	public virtual void Add(ProviderBase provider)
	{
	}
}
