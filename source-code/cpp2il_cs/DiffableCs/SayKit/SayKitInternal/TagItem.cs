namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class TagItem
{
	public string Name; //Field offset: 0x10
	public int Timestapm; //Field offset: 0x18
	public int Spikes; //Field offset: 0x1C
	public int Seconds; //Field offset: 0x20
	public bool IsTimeTag; //Field offset: 0x24
	public string Extra; //Field offset: 0x28

	public TagItem(string name, int timestamp, string extra, int seconds = 0, bool isTimetag = false) { }

}

