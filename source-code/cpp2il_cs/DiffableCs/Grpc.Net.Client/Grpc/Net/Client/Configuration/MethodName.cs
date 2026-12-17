namespace Grpc.Net.Client.Configuration;

[Nullable(0)]
[NullableContext(2)]
public sealed class MethodName : ConfigObject
{
	[Nullable(1)]
	public static readonly MethodName Default; //Field offset: 0x0

	public string Method
	{
		 get { } //Length: 104
	}

	public string Service
	{
		 get { } //Length: 104
	}

	private static MethodName() { }

	[NullableContext(1)]
	internal MethodName(IDictionary<String, Object> inner) { }

	public string get_Method() { }

	public string get_Service() { }

}

