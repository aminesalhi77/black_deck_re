namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class SayKitRemoteData
{
	public int Version; //Field offset: 0x10
	public string Error; //Field offset: 0x18
	public string Platform; //Field offset: 0x20
	public List<SayKitRemoteConfiguration> Configuration; //Field offset: 0x28

	public SayKitRemoteData() { }

}

