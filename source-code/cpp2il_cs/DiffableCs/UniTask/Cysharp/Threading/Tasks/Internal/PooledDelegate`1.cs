namespace Cysharp.Threading.Tasks.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class PooledDelegate : ITaskPoolNode<PooledDelegate`1<T>>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c<T> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal int <.cctor>b__4_0() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
	private static TaskPool<PooledDelegate`1<T>> pool; //Field offset: 0x0
	private PooledDelegate<T> nextNode; //Field offset: 0x0
	private readonly Action<T> runDelegate; //Field offset: 0x0
	private Action continuation; //Field offset: 0x0

	public override PooledDelegate<T>& NextNode
	{
		 get { } //Length: 8
	}

	private static PooledDelegate`1() { }

	private PooledDelegate`1() { }

	public static Action<T> Create(Action continuation) { }

	public override PooledDelegate<T>& get_NextNode() { }

	private void Run(T _) { }

}

