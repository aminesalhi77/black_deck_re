namespace Spine;

public class Event
{
	internal readonly EventData data;

	internal readonly float time;

	internal int intValue;

	internal float floatValue;

	internal string stringValue;

	internal float volume;

	internal float balance;

	public EventData Data => null;

	public Event(float time, EventData data)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
