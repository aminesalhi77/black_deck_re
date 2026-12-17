namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::Class (4))]
public sealed class InitializationEventAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <EventName>k__BackingField; //Field offset: 0x10

	public string EventName
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InitializationEventAttribute(string eventName) { }

	[CompilerGenerated]
	public string get_EventName() { }

}

