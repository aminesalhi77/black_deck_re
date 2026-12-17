using System;
using System.Collections.Generic;
using System.Reflection;
using Newtonsoft.Json;

public class RPCParser
{
	public delegate object RpcMethod(List<object> param);

	protected Dictionary<string, RpcMethod> RPCHandler;

	protected Dictionary<string, (object instance, MethodInfo method)> Listeners;

	private JsonSerializerSettings settings;

	public string HandleMessage(string json)
	{
		return null;
	}

	public string formatRequest(string method, object idAction, List<object> param = null)
	{
		return null;
	}

	public string formatResponse(object idAction, object result)
	{
		return null;
	}

	public string formatResponseError(object idAction, IDictionary<string, object> data, Exception e)
	{
		return null;
	}

	public void addRpcMethod(string name, RpcMethod method)
	{
	}

	public void addListener(object instance, string name, MethodInfo method)
	{
	}
}
