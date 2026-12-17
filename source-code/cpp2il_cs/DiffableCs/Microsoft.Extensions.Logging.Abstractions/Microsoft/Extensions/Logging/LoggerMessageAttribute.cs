namespace Microsoft.Extensions.Logging;

[AttributeUsage(AttributeTargets::Method (64))]
[Nullable(0)]
[NullableContext(1)]
public sealed class LoggerMessageAttribute : Attribute
{
	[CompilerGenerated]
	private int <EventId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <EventName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private LogLevel <Level>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Message>k__BackingField; //Field offset: 0x28

	public int EventId
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(2)]
	public string EventName
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public LogLevel Level
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Message
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public LoggerMessageAttribute() { }

	[CompilerGenerated]
	public void set_EventId(int value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void set_EventName(string value) { }

	[CompilerGenerated]
	public void set_Level(LogLevel value) { }

	[CompilerGenerated]
	public void set_Message(string value) { }

}

