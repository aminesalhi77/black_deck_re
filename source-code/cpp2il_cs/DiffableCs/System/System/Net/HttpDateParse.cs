namespace System.Net;

internal static class HttpDateParse
{
	private const int BASE_DEC = 10; //Field offset: 0x0
	private const int DATE_TOKEN_JUNE = 6; //Field offset: 0x0
	private const int DATE_TOKEN_JULY = 7; //Field offset: 0x0
	private const int DATE_TOKEN_AUGUST = 8; //Field offset: 0x0
	private const int DATE_TOKEN_SEPTEMBER = 9; //Field offset: 0x0
	private const int DATE_TOKEN_OCTOBER = 10; //Field offset: 0x0
	private const int DATE_TOKEN_NOVEMBER = 11; //Field offset: 0x0
	private const int DATE_TOKEN_DECEMBER = 12; //Field offset: 0x0
	private const int DATE_TOKEN_LAST_MONTH = 13; //Field offset: 0x0
	private const int DATE_TOKEN_SUNDAY = 0; //Field offset: 0x0
	private const int DATE_TOKEN_MONDAY = 1; //Field offset: 0x0
	private const int DATE_TOKEN_TUESDAY = 2; //Field offset: 0x0
	private const int DATE_TOKEN_WEDNESDAY = 3; //Field offset: 0x0
	private const int DATE_TOKEN_THURSDAY = 4; //Field offset: 0x0
	private const int DATE_TOKEN_FRIDAY = 5; //Field offset: 0x0
	private const int DATE_TOKEN_SATURDAY = 6; //Field offset: 0x0
	private const int DATE_TOKEN_LAST_DAY = 7; //Field offset: 0x0
	private const int DATE_TOKEN_GMT = -1000; //Field offset: 0x0
	private const int DATE_TOKEN_MAY = 5; //Field offset: 0x0
	private const int DATE_TOKEN_LAST = -1000; //Field offset: 0x0
	private const int DATE_TOKEN_APRIL = 4; //Field offset: 0x0
	private const int DATE_TOKEN_FEBRUARY = 2; //Field offset: 0x0
	private const int DATE_INDEX_DAY_OF_WEEK = 0; //Field offset: 0x0
	private const int DATE_1123_INDEX_DAY = 1; //Field offset: 0x0
	private const int DATE_1123_INDEX_MONTH = 2; //Field offset: 0x0
	private const int DATE_1123_INDEX_YEAR = 3; //Field offset: 0x0
	private const int DATE_1123_INDEX_HRS = 4; //Field offset: 0x0
	private const int DATE_1123_INDEX_MINS = 5; //Field offset: 0x0
	private const int DATE_1123_INDEX_SECS = 6; //Field offset: 0x0
	private const int DATE_ANSI_INDEX_MONTH = 1; //Field offset: 0x0
	private const int DATE_ANSI_INDEX_DAY = 2; //Field offset: 0x0
	private const int DATE_ANSI_INDEX_HRS = 3; //Field offset: 0x0
	private const int DATE_ANSI_INDEX_MINS = 4; //Field offset: 0x0
	private const int DATE_ANSI_INDEX_SECS = 5; //Field offset: 0x0
	private const int DATE_ANSI_INDEX_YEAR = 6; //Field offset: 0x0
	private const int DATE_INDEX_TZ = 7; //Field offset: 0x0
	private const int DATE_INDEX_LAST = 7; //Field offset: 0x0
	private const int MAX_FIELD_DATE_ENTRIES = 8; //Field offset: 0x0
	private const int DATE_TOKEN_JANUARY = 1; //Field offset: 0x0
	private const int DATE_TOKEN_Microsoft = 3; //Field offset: 0x0
	private const int DATE_TOKEN_ERROR = -999; //Field offset: 0x0

	private static char MAKE_UPPER(char c) { }

	private static int MapDayMonthToDword(Char[] lpszDay, int index) { }

	public static bool ParseHttpDate(string DateString, out DateTime dtOut) { }

}

