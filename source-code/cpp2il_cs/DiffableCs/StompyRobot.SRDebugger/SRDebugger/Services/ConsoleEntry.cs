namespace SRDebugger.Services;

[Nullable(0)]
[NullableContext(1)]
public class ConsoleEntry
{
	private const int MessagePreviewLength = 180; //Field offset: 0x0
	private const int StackTracePreviewLength = 120; //Field offset: 0x0
	private string _messagePreview; //Field offset: 0x10
	private string _stackTracePreview; //Field offset: 0x18
	public int Count; //Field offset: 0x20
	public LogType LogType; //Field offset: 0x24
	public string Message; //Field offset: 0x28
	public string StackTrace; //Field offset: 0x30

	public string MessagePreview
	{
		 get { } //Length: 212
	}

	public string StackTracePreview
	{
		 get { } //Length: 212
	}

	public ConsoleEntry() { }

	public ConsoleEntry(ConsoleEntry other) { }

	public string get_MessagePreview() { }

	public string get_StackTracePreview() { }

	public bool Matches(ConsoleEntry other) { }

}

