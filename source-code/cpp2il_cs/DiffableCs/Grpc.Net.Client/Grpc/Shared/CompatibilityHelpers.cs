namespace Grpc.Shared;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class CompatibilityHelpers
{
	[CompilerGenerated]
	private struct <<AwaitWithYieldAsync>g__AwaitWithYieldAsyncCore|7_0>d : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public Task<T> callTask; //Field offset: 0x0
		[Nullable(0)]
		private T <status>5__2; //Field offset: 0x0
		[Nullable(0)]
		private ConfiguredTaskAwaiter<T> <>u__1; //Field offset: 0x0
		private YieldAwaiter <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2})]
		public Action<Object, CancellationToken> callback; //Field offset: 0x10
		public CancellationToken cancellationToken; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		[NullableContext(0)]
		internal void <RegisterWithCancellationTokenCallback>b__0(object state) { }

	}


	[AsyncStateMachine(typeof(<<AwaitWithYieldAsync>g__AwaitWithYieldAsyncCore|7_0>d`1))]
	[CompilerGenerated]
	internal static Task<T> <AwaitWithYieldAsync>g__AwaitWithYieldAsyncCore|7_0(Task<T> callTask) { }

	public static Task<T> AwaitWithYieldAsync(Task<T> callTask) { }

	public static int IndexOf(string s, char value, StringComparison comparisonType) { }

	[Extension]
	public static bool IsCompletedSuccessfully(Task task) { }

	[NullableContext(2)]
	public static CancellationTokenRegistration RegisterWithCancellationTokenCallback(CancellationToken cancellationToken, Action<Object, CancellationToken> callback, object state) { }

}

