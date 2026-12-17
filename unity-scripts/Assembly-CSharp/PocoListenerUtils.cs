using System.Collections.Generic;
using System.Reflection;
using Newtonsoft.Json.Linq;

public static class PocoListenerUtils
{
	public static void SubscribePocoListeners(RPCParser rpc, PocoListenersBase listeners)
	{
	}

	public static object HandleInvocation(Dictionary<string, (object instance, MethodInfo method)> listeners, Dictionary<string, object> data)
	{
		return null;
	}

	private static object[] GetInvocationArgs(JObject paramsObject, MethodInfo method)
	{
		return null;
	}
}
