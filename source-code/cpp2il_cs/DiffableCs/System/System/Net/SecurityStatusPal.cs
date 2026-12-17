namespace System.Net;

[IsReadOnly]
internal struct SecurityStatusPal
{
	public readonly SecurityStatusPalErrorCode ErrorCode; //Field offset: 0x0
	public readonly Exception Exception; //Field offset: 0x8

	public SecurityStatusPal(SecurityStatusPalErrorCode errorCode, Exception exception = null) { }

	public virtual string ToString() { }

}

