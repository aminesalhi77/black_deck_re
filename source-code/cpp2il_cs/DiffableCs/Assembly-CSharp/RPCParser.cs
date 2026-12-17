//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public class RPCParser
{
	[NullableContext(0)]
	internal sealed class RpcMethod : MulticastDelegate
	{

		public RpcMethod(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(List<Object> param, AsyncCallback callback, object object) { }

		public override object EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override object Invoke(List<Object> param) { }

	}

	protected Dictionary<String, RpcMethod> RPCHandler; //Field offset: 0x10
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 0, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"instance", "method"})]
	protected Dictionary<String, ValueTuple`2<Object, MethodInfo>> Listeners; //Field offset: 0x18
	private JsonSerializerSettings settings; //Field offset: 0x20

	public RPCParser() { }

	public void addListener(object instance, string name, MethodInfo method) { }

	public void addRpcMethod(string name, RpcMethod method) { }

	public string formatRequest(string method, object idAction, List<Object> param = null) { }

	public string formatResponse(object idAction, object result) { }

	public string formatResponseError(object idAction, IDictionary<String, Object> data, Exception e) { }

	public string HandleMessage(string json) { }

}

