namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public static class SayKitStackTraceParser
{
	private const string FrameArgsRegex = "\s?\(.*\)"; //Field offset: 0x0
	private const string FrameRegexWithoutFileInfo = "(?<class>[^\s]+)\.(?<method>[^\s\.]+)\s?\(.*\)"; //Field offset: 0x0
	private const string FrameRegexWithFileInfo = "(?<class>[^\s]+)\.(?<method>[^\s\.]+)\s?\(.*\) .*[/|\\](?<file>.+):(?<line>\d+)"; //Field offset: 0x0
	private const string MonoFilenameUnknownString = "<filename unknown>"; //Field offset: 0x0
	private static readonly String[] StringDelimiters; //Field offset: 0x0

	private static SayKitStackTraceParser() { }

	private static void HandleError(Exception e) { }

	private static bool ParseFrame(string stackTraceLine, out Dictionary<String, String>& frameData) { }

	private static IEnumerable<Dictionary`2<String, String>> ParseStackTrace(string stackTrace) { }

	public static string ParseStackTraceString(Exception exception) { }

}

