namespace System.Net;

internal static class HttpDateParse
{
	private const int BASE_DEC = 10;

	private const int DATE_INDEX_DAY_OF_WEEK = 0;

	private const int DATE_1123_INDEX_DAY = 1;

	private const int DATE_1123_INDEX_MONTH = 2;

	private const int DATE_1123_INDEX_YEAR = 3;

	private const int DATE_1123_INDEX_HRS = 4;

	private const int DATE_1123_INDEX_MINS = 5;

	private const int DATE_1123_INDEX_SECS = 6;

	private const int DATE_ANSI_INDEX_MONTH = 1;

	private const int DATE_ANSI_INDEX_DAY = 2;

	private const int DATE_ANSI_INDEX_HRS = 3;

	private const int DATE_ANSI_INDEX_MINS = 4;

	private const int DATE_ANSI_INDEX_SECS = 5;

	private const int DATE_ANSI_INDEX_YEAR = 6;

	private const int DATE_INDEX_TZ = 7;

	private const int DATE_INDEX_LAST = 7;

	private const int MAX_FIELD_DATE_ENTRIES = 8;

	private const int DATE_TOKEN_JANUARY = 1;

	private const int DATE_TOKEN_FEBRUARY = 2;

	private const int DATE_TOKEN_Microsoft = 3;

	private const int DATE_TOKEN_APRIL = 4;

	private const int DATE_TOKEN_MAY = 5;

	private const int DATE_TOKEN_JUNE = 6;

	private const int DATE_TOKEN_JULY = 7;

	private const int DATE_TOKEN_AUGUST = 8;

	private const int DATE_TOKEN_SEPTEMBER = 9;

	private const int DATE_TOKEN_OCTOBER = 10;

	private const int DATE_TOKEN_NOVEMBER = 11;

	private const int DATE_TOKEN_DECEMBER = 12;

	private const int DATE_TOKEN_LAST_MONTH = 13;

	private const int DATE_TOKEN_SUNDAY = 0;

	private const int DATE_TOKEN_MONDAY = 1;

	private const int DATE_TOKEN_TUESDAY = 2;

	private const int DATE_TOKEN_WEDNESDAY = 3;

	private const int DATE_TOKEN_THURSDAY = 4;

	private const int DATE_TOKEN_FRIDAY = 5;

	private const int DATE_TOKEN_SATURDAY = 6;

	private const int DATE_TOKEN_LAST_DAY = 7;

	private const int DATE_TOKEN_GMT = -1000;

	private const int DATE_TOKEN_LAST = -1000;

	private const int DATE_TOKEN_ERROR = -999;

	private static char MAKE_UPPER(char c)
	{
		return '\0';
	}

	private static int MapDayMonthToDword(char[] lpszDay, int index)
	{
		return 0;
	}

	public static bool ParseHttpDate(string DateString, out DateTime dtOut)
	{
		dtOut = default;
		return false;
	}
}
