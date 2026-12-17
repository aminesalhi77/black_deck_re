using System.Collections.Generic;

namespace Grpc.Net.Client.Configuration;

public sealed class MethodName : ConfigObject
{
	public static readonly MethodName Default;

	public string? Service => null;

	public string? Method => null;

	internal MethodName(IDictionary<string, object> inner)
	{
	}
}
