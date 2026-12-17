namespace PlayFab;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class WsaReflectionExtensions
{

	[Extension]
	public static Type AsType(Type type) { }

	[Extension]
	public static Delegate CreateDelegate(MethodInfo methodInfo, Type delegateType, object instance) { }

	[Extension]
	public static string GetDelegateName(Delegate delegateInstance) { }

	[Extension]
	public static Type GetTypeInfo(Type type) { }

}

