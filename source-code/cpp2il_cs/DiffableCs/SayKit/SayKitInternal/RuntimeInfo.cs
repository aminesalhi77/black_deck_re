namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class RuntimeInfo
{
	public string version; //Field offset: 0x10
	public string idfa; //Field offset: 0x18
	public string idfv; //Field offset: 0x20
	public string deviceOs; //Field offset: 0x28
	public string deviceModel; //Field offset: 0x30
	public string language; //Field offset: 0x38

	public RuntimeInfo() { }

}

