namespace Mono.Util;

[AttributeUsage(AttributeTargets::Method (64))]
[Conditional("FULL_AOT_RUNTIME")]
[Conditional("MONOTOUCH")]
[Conditional("UNITY")]
internal sealed class MonoPInvokeCallbackAttribute : Attribute
{

	public MonoPInvokeCallbackAttribute(Type t) { }

}

