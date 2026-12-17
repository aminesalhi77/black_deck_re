namespace Cysharp.Net.Http;

[Nullable(0)]
[NullableContext(1)]
internal class NativeRuntime
{
	[CompilerGenerated]
	private static readonly NativeRuntime <Instance>k__BackingField; //Field offset: 0x0
	private readonly object _lock; //Field offset: 0x10
	internal int _refCount; //Field offset: 0x18
	[Nullable(2)]
	private YahaRuntimeSafeHandle _handle; //Field offset: 0x20
	private Nullable<Int32> _workerThreads; //Field offset: 0x28

	public static NativeRuntime Instance
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	private static NativeRuntime() { }

	private NativeRuntime() { }

	public YahaRuntimeSafeHandle Acquire() { }

	[CompilerGenerated]
	public static NativeRuntime get_Instance() { }

	public void Release() { }

}

