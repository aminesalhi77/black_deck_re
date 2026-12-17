using System.Collections.Generic;
using Grpc.Net.Client.Internal.Configuration;

namespace Grpc.Net.Client.Configuration;

public abstract class ConfigObject : IConfigValue
{
	public IDictionary<string, object> Inner { get; }

	object IConfigValue.Inner => null;

	internal ConfigObject()
	{
	}

	internal ConfigObject(IDictionary<string, object> inner)
	{
	}

	internal T? GetValue<T>(string key)
	{
		return default;
	}

	internal void SetValue<T>(string key, T? value)
	{
	}
}
