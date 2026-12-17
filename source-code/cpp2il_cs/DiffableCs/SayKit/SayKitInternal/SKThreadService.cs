namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class SKThreadService
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		[Nullable(0)]
		public T result; //Field offset: 0x0
		[Nullable(0)]
		public Func<T> action; //Field offset: 0x0

		public <>c__DisplayClass10_0`1() { }

		[NullableContext(0)]
		internal void <RunOnMainThreadWithResult>b__0(object _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		[Nullable(0)]
		public Action action; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		[NullableContext(0)]
		internal void <RunOnMainThread>b__0(object _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		[Nullable(0)]
		public Action action; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public Action<Exception> onError; //Field offset: 0x18
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x20

		public <>c__DisplayClass9_0() { }

		[NullableContext(0)]
		internal void <RunOnMainThread>b__0(object _) { }

	}

	private static SKThreadService _instance; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly SKThreadService <Instance>k__BackingField; //Field offset: 0x8
	private readonly SynchronizationContext _synchronizationContext; //Field offset: 0x10

	public static SKThreadService Instance
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	private static bool IsMainThread
	{
		private get { } //Length: 44
	}

	private static SKThreadService() { }

	private SKThreadService() { }

	[CompilerGenerated]
	public static SKThreadService get_Instance() { }

	private static bool get_IsMainThread() { }

	public void RunOnMainThread(Action action) { }

	public void RunOnMainThread(Action action, Action<Exception> onError, Action onComplete = null) { }

	public T RunOnMainThreadWithResult(Func<T> action) { }

}

