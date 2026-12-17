namespace Cysharp.Net.Http;

internal sealed class YahaRequestContextSafeHandle : SafeHandle
{
	[Nullable(2)]
	private YahaContextSafeHandle _parent; //Field offset: 0x20
	private readonly int _requestSequence; //Field offset: 0x28

	public virtual bool IsInvalid
	{
		 get { } //Length: 16
	}

	public YahaRequestContextSafeHandle(YahaNativeRequestContext* context, int requestSequence) { }

	public YahaNativeRequestContext* DangerousGet() { }

	public virtual bool get_IsInvalid() { }

	protected virtual bool ReleaseHandle() { }

	[NullableContext(1)]
	public void SetParent(YahaContextSafeHandle parent) { }

}

