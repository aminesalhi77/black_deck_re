namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public static class TimerFormater
{
	private static Utf8PreparedFormat<Int32> FormatSeconds; //Field offset: 0x0
	private static Utf8PreparedFormat<Int32, Int32> FormatSecondsAndMinutes; //Field offset: 0x8
	private static Utf8PreparedFormat<Int32, Int32> FormatHoursAndMinutes; //Field offset: 0x10
	private static Utf8PreparedFormat<Int32, Int32> FormatDaysAndHours; //Field offset: 0x18
	private static Utf8PreparedFormat<Int32> FormatDays; //Field offset: 0x20
	private static Utf8PreparedFormat<Int32> FormatHours; //Field offset: 0x28
	private static Utf8PreparedFormat<Int32> FormatMinutes; //Field offset: 0x30
	private static string LastUsedLanguage; //Field offset: 0x38

	private static TimerFormater() { }

	public static string GetHoursString(TimeSpan timeSpan) { }

	public static string GetMinutesString(TimeSpan timeSpan) { }

	public static string GetTimeAgoSimpleString(string localizeKey, TimeSpan passedTime) { }

	public static string GetTimeAgoString(string localizeKey, TimeSpan passedTime) { }

	public static string GetTimerString(TimeSpan timeSpan) { }

	private static void UpdateFormats() { }

}

