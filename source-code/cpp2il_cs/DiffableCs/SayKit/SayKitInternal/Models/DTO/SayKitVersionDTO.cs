namespace SayKitInternal.Models.DTO;

[Nullable(0)]
[NullableContext(1)]
public class SayKitVersionDTO
{
	public string version; //Field offset: 0x10
	public string comment; //Field offset: 0x18
	public int enabled; //Field offset: 0x20
	public string binded; //Field offset: 0x28

	public SayKitVersionDTO() { }

}

