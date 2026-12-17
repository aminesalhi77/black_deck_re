namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class SayKitAdInfo
{
	public string adTime; //Field offset: 0x10
	public string adType; //Field offset: 0x18
	public string adNetwork; //Field offset: 0x20
	public string creativeId; //Field offset: 0x28

	public SayKitAdInfo(string adTime, string adType, string adNetwork, string creativeId) { }

}

