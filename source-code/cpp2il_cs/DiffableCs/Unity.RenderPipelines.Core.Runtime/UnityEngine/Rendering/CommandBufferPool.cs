namespace UnityEngine.Rendering;

[Nullable(0)]
[NullableContext(1)]
public static class CommandBufferPool
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__4_0(CommandBuffer x) { }

	}

	private static ObjectPool<CommandBuffer> s_BufferPool; //Field offset: 0x0

	private static CommandBufferPool() { }

	public static CommandBuffer Get() { }

	public static CommandBuffer Get(string name) { }

	public static void Release(CommandBuffer buffer) { }

}

