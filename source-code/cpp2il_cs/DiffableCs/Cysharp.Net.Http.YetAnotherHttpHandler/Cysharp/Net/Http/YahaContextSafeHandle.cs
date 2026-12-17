namespace Cysharp.Net.Http;

internal sealed class YahaContextSafeHandle : SafeHandle
{
	[Nullable(2)]
	private YahaRuntimeSafeHandle _parent; //Field offset: 0x20
	private readonly int _instanceId; //Field offset: 0x28

	public virtual bool IsInvalid
	{
		 get { } //Length: 16
	}

	public YahaContextSafeHandle(YahaNativeContext* context, int instanceId) { }

	public YahaNativeContext* DangerousGet() { }

	public virtual bool get_IsInvalid() { }

	protected virtual bool ReleaseHandle() { }

	[NullableContext(1)]
	public void SetParent(YahaRuntimeSafeHandle parent) { }

}

