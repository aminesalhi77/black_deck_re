namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class SayKitDebug
{
	private static bool _debugFlag; //Field offset: 0x0
	private const string LogTag = "[SayKit Unity]: "; //Field offset: 0x0
	private const string LogTagError = "[SayKit Unity][Error]: "; //Field offset: 0x0
	private static LogLevel _logLevel; //Field offset: 0x4
	public static bool disableSayKitLogs; //Field offset: 0x8

	public SayKitDebug() { }

	public static void InitDebugLogs(bool debugFlag) { }

	public static void Log(string logMessage) { }

	public static void LogError(string logMessage) { }

	public static void LogFormat(string format, Object[] args) { }

	private static void LogMessage(string message) { }

	public static void LogWarning(string message) { }

}

