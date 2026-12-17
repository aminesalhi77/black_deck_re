using System.Diagnostics;

namespace Grpc.Core;

[DebuggerDisplay("Name = {Name}, ServiceName = {ServiceName}, Type = {Type}")]
public class Method<TRequest, TResponse> : IMethod where TRequest : notnull where TResponse : notnull
{
	private readonly MethodType type;

	private readonly string serviceName;

	private readonly string name;

	private readonly Marshaller<TRequest> requestMarshaller;

	private readonly Marshaller<TResponse> responseMarshaller;

	private readonly string fullName;

	public MethodType Type => MethodType.Unary;

	public string ServiceName => null;

	public string Name => null;

	public Marshaller<TRequest> RequestMarshaller => null;

	public Marshaller<TResponse> ResponseMarshaller => null;

	public string FullName => null;

	public Method(MethodType type, string serviceName, string name, Marshaller<TRequest> requestMarshaller, Marshaller<TResponse> responseMarshaller)
	{
	}

	internal static string GetFullName(string serviceName, string methodName)
	{
		return null;
	}
}
