namespace System.Net;

internal readonly struct SecurityStatusPal(SecurityStatusPalErrorCode errorCode, Exception exception = null)
{
	public readonly SecurityStatusPalErrorCode ErrorCode = SecurityStatusPalErrorCode.NotSet;

	public readonly Exception Exception = null;

	public override string ToString()
	{
		return null;
	}
}
