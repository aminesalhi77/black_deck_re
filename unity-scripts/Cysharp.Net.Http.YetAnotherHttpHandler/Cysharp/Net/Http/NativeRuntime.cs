namespace Cysharp.Net.Http;

internal class NativeRuntime
{
	private readonly object _lock;

	internal int _refCount;

	private YahaRuntimeSafeHandle? _handle;

	private int? _workerThreads;

	public static NativeRuntime Instance { get; }

	private NativeRuntime()
	{
	}

	public YahaRuntimeSafeHandle Acquire()
	{
		return null;
	}

	public void Release()
	{
	}
}
