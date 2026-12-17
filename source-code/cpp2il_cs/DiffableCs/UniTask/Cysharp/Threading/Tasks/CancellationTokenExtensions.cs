namespace Cysharp.Threading.Tasks;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class CancellationTokenExtensions
{
	private static readonly Action<Object> cancellationTokenCallback; //Field offset: 0x0
	private static readonly Action<Object> disposeCallback; //Field offset: 0x8

	private static CancellationTokenExtensions() { }

	private static void Callback(object state) { }

	private static void DisposeCallback(object state) { }

	[Extension]
	public static CancellationTokenRegistration RegisterWithoutCaptureExecutionContext(CancellationToken cancellationToken, Action<Object> callback, object state) { }

}

