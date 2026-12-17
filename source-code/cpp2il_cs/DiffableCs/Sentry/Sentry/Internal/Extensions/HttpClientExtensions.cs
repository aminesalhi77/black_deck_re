namespace Sentry.Internal.Extensions;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class HttpClientExtensions
{
	[CompilerGenerated]
	private struct <ReadAsJsonAsync>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<JsonElement> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public HttpContent content; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<Stream> <>u__1; //Field offset: 0x30
		[Nullable(0)]
		private Stream <>7__wrap1; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private ConfiguredTaskAwaiter<JsonDocument> <>u__2; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	[Extension]
	public static JsonElement ReadAsJson(HttpContent content) { }

	[AsyncStateMachine(typeof(<ReadAsJsonAsync>d__0))]
	[Extension]
	public static Task<JsonElement> ReadAsJsonAsync(HttpContent content, CancellationToken cancellationToken = null) { }

	[Extension]
	public static string ReadAsString(HttpContent content) { }

}

