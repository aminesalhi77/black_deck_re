namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class SKCommand
{
	public string kind; //Field offset: 0x10
	public string hash; //Field offset: 0x18
	public float pfloat; //Field offset: 0x20
	public int pint; //Field offset: 0x24
	public string pstr; //Field offset: 0x28

	public SKCommand() { }

}

