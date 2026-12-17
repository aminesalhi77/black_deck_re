namespace UnityEngine.ResourceManagement.Util;

public class SerializedTypeRestrictionAttribute : Attribute
{
	[Nullable(1)]
	public Type type; //Field offset: 0x10

	public SerializedTypeRestrictionAttribute() { }

}

