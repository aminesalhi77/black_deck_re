namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class ImpressionData
{
	public int FirstStartTimestamp; //Field offset: 0x10
	public List<ImpressionObject> Data; //Field offset: 0x18
	public List<String> AnalyzedEvents; //Field offset: 0x20

	public ImpressionData() { }

}

