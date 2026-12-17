namespace System.Threading;

[Extension]
internal static class CancellationTokenExtensions
{

	[Extension]
	[NullableContext(1)]
	internal static CancellationTokenRegistration UnsafeRegister(CancellationToken cancellationToken, Action<Object> callback, object state) { }

}

