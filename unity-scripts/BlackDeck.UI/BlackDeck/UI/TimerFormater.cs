using System;
using Cysharp.Text;

namespace BlackDeck.UI;

public static class TimerFormater
{
	private static Utf8PreparedFormat<int> FormatSeconds;

	private static Utf8PreparedFormat<int, int> FormatSecondsAndMinutes;

	private static Utf8PreparedFormat<int, int> FormatHoursAndMinutes;

	private static Utf8PreparedFormat<int, int> FormatDaysAndHours;

	private static Utf8PreparedFormat<int> FormatDays;

	private static Utf8PreparedFormat<int> FormatHours;

	private static Utf8PreparedFormat<int> FormatMinutes;

	private static string LastUsedLanguage;

	private static void UpdateFormats()
	{
	}

	public static string GetHoursString(TimeSpan timeSpan)
	{
		return null;
	}

	public static string GetMinutesString(TimeSpan timeSpan)
	{
		return null;
	}

	public static string GetTimerString(TimeSpan timeSpan)
	{
		return null;
	}

	public static string GetTimeAgoString(string localizeKey, TimeSpan passedTime)
	{
		return null;
	}

	public static string GetTimeAgoSimpleString(string localizeKey, TimeSpan passedTime)
	{
		return null;
	}
}
