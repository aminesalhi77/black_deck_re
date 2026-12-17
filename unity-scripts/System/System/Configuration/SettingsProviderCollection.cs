using System.Configuration.Provider;

namespace System.Configuration;

public class SettingsProviderCollection : ProviderCollection
{
	public SettingsProvider this[string name] => null;

	public override void Add(ProviderBase provider)
	{
	}
}
