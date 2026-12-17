namespace Cysharp.Net.Http;

internal sealed class YahaRuntimeSafeHandle : SafeHandle
{

	public virtual bool IsInvalid
	{
		 get { } //Length: 16
	}

	public YahaRuntimeSafeHandle(YahaNativeRuntimeContext* runtime) { }

	public YahaNativeRuntimeContext* DangerousGet() { }

	public virtual bool get_IsInvalid() { }

	protected virtual bool ReleaseHandle() { }

}

