using System;
using System.Diagnostics;

namespace Mono.Util;

[Conditional("FULL_AOT_RUNTIME")]
[Conditional("MONOTOUCH")]
[Conditional("UNITY")]
[AttributeUsage(AttributeTargets.Method)]
internal sealed class MonoPInvokeCallbackAttribute : Attribute
{
	public MonoPInvokeCallbackAttribute(Type t)
	{
	}
}
