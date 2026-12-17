//Type is in global namespace

[Nullable(0)]
[NullableContext(1)]
public static class PocoListenerUtils
{

	private static Object[] GetInvocationArgs(JObject paramsObject, MethodInfo method) { }

	public static object HandleInvocation(Dictionary<String, ValueTuple`2<Object, MethodInfo>> listeners, Dictionary<String, Object> data) { }

	public static void SubscribePocoListeners(RPCParser rpc, PocoListenersBase listeners) { }

}

