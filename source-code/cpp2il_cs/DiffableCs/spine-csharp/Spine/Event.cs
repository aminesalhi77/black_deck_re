namespace Spine;

[Nullable(0)]
[NullableContext(1)]
public class Event
{
	internal readonly EventData data; //Field offset: 0x10
	internal readonly float time; //Field offset: 0x18
	internal int intValue; //Field offset: 0x1C
	internal float floatValue; //Field offset: 0x20
	internal string stringValue; //Field offset: 0x28
	internal float volume; //Field offset: 0x30
	internal float balance; //Field offset: 0x34

	public EventData Data
	{
		 get { } //Length: 8
	}

	public Event(float time, EventData data) { }

	public EventData get_Data() { }

	public virtual string ToString() { }

}

