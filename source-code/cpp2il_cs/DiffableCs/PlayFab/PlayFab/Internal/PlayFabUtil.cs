namespace PlayFab.Internal;

[Nullable(0)]
[NullableContext(1)]
public static class PlayFabUtil
{
	[ThreadStatic]
	private static StringBuilder _sb; //Field offset: 0x80000000
	private static string _localSettingsFileName; //Field offset: 0x0
	public const int DEFAULT_UTC_OUTPUT_INDEX = 2; //Field offset: 0x0
	public const int DEFAULT_LOCAL_OUTPUT_INDEX = 9; //Field offset: 0x0
	public static readonly String[] _defaultDateTimeFormats; //Field offset: 0x8
	public static DateTimeStyles DateTimeStyles; //Field offset: 0x10

	public static string timeStamp
	{
		 get { } //Length: 180
	}

	public static string utcTimeStamp
	{
		 get { } //Length: 180
	}

	private static PlayFabUtil() { }

	public static string Format(string text, Object[] args) { }

	public static string get_timeStamp() { }

	public static string get_utcTimeStamp() { }

	internal static string GetLocalSettingsFileProperty(string propertyKey) { }

	public static string ReadAllFileText(string filename) { }

	public static T TryEnumParse(string value, T defaultValue) { }

}

