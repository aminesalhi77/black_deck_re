namespace Grpc.Core;

[DebuggerDisplay("Name = {Name}, ServiceName = {ServiceName}, Type = {Type}")]
[Nullable(0)]
[NullableContext(1)]
public class Method : IMethod
{
	private readonly MethodType type; //Field offset: 0x0
	private readonly string serviceName; //Field offset: 0x0
	private readonly string name; //Field offset: 0x0
	private readonly Marshaller<TRequest> requestMarshaller; //Field offset: 0x0
	private readonly Marshaller<TResponse> responseMarshaller; //Field offset: 0x0
	private readonly string fullName; //Field offset: 0x0

	public override string FullName
	{
		 get { } //Length: 8
	}

	public override string Name
	{
		 get { } //Length: 8
	}

	public Marshaller<TRequest> RequestMarshaller
	{
		 get { } //Length: 8
	}

	public Marshaller<TResponse> ResponseMarshaller
	{
		 get { } //Length: 8
	}

	public override string ServiceName
	{
		 get { } //Length: 8
	}

	public override MethodType Type
	{
		 get { } //Length: 8
	}

	public Method`2(MethodType type, string serviceName, string name, Marshaller<TRequest> requestMarshaller, Marshaller<TResponse> responseMarshaller) { }

	public override string get_FullName() { }

	public override string get_Name() { }

	public Marshaller<TRequest> get_RequestMarshaller() { }

	public Marshaller<TResponse> get_ResponseMarshaller() { }

	public override string get_ServiceName() { }

	public override MethodType get_Type() { }

	internal static string GetFullName(string serviceName, string methodName) { }

}

