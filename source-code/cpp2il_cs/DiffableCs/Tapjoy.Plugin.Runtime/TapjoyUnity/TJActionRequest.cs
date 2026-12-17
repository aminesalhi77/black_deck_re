namespace TapjoyUnity;

[Nullable(0)]
[NullableContext(1)]
public sealed class TJActionRequest
{
	public string requestID; //Field offset: 0x10
	public string token; //Field offset: 0x18

	internal TJActionRequest(string requestID, string token) { }

	public void Cancelled() { }

	public void Completed() { }

	protected virtual void Finalize() { }

}

