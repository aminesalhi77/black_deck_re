using System.Collections.Generic;

namespace Microsoft.Extensions.Logging;

internal sealed class LogValuesFormatter
{
	private static readonly char[] FormatDelimiters;

	private readonly string _format;

	private readonly List<string> _valueNames;

	public string OriginalFormat { get; private set; }

	public List<string> ValueNames => null;

	public LogValuesFormatter(string format)
	{
	}

	private static int FindBraceIndex(string format, char brace, int startIndex, int endIndex)
	{
		return 0;
	}

	private static int FindIndexOfAny(string format, char[] chars, int startIndex, int endIndex)
	{
		return 0;
	}

	internal string Format()
	{
		return null;
	}

	internal string Format(object? arg0)
	{
		return null;
	}

	internal string? Format(object? arg0, object? arg1)
	{
		return null;
	}

	internal string? Format(object? arg0, object? arg1, object? arg2)
	{
		return null;
	}

	private object FormatArgument(object value)
	{
		return null;
	}
}
