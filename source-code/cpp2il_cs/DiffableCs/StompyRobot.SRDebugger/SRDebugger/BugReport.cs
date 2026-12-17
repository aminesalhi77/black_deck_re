namespace SRDebugger;

[Nullable(0)]
[NullableContext(1)]
public class BugReport
{
	public List<ConsoleEntry> ConsoleLog; //Field offset: 0x10
	public string Email; //Field offset: 0x18
	public Byte[] ScreenshotData; //Field offset: 0x20
	public Dictionary<String, Dictionary`2<String, Object>> SystemInformation; //Field offset: 0x28
	public string UserDescription; //Field offset: 0x30

	public BugReport() { }

}

