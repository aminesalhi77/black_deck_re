namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class InAppResponseData
{
	public bool success; //Field offset: 0x10
	public bool seen_before; //Field offset: 0x11
	public string message; //Field offset: 0x18
	public string adjust_iap_token; //Field offset: 0x20

	public InAppResponseData() { }

}

