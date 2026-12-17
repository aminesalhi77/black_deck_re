namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class ImpressionObject
{
	public string Type; //Field offset: 0x10
	public int Timestamp; //Field offset: 0x18
	public float CPM; //Field offset: 0x1C

	public ImpressionObject(string type, int timestamp) { }

}

