using System;
using Grpc.Net.Client.Configuration;

namespace Grpc.Net.Client.Internal.Configuration;

internal sealed class ConfigProperty<TValue, TInner> where TValue : notnull, IConfigValue where TInner : notnull
{
	private TValue? _value;

	private readonly Func<TInner?, TValue?> _valueFactory;

	private readonly string _key;

	public ConfigProperty(Func<TInner?, TValue?> valueFactory, string key)
	{
	}

	public TValue GetValue(ConfigObject inner)
	{
		return default;
	}

	public void SetValue(ConfigObject inner, TValue? value)
	{
	}
}
