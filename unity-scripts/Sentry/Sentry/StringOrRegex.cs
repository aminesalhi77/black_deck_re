using System.ComponentModel;
using System.Text.RegularExpressions;

namespace Sentry;

[TypeConverter(typeof(StringOrRegexTypeConverter))]
public class StringOrRegex
{
	internal readonly Regex? _regex;

	internal readonly string? _string;

	public StringOrRegex(string stringOrRegex)
	{
	}

	public static implicit operator StringOrRegex(string stringOrRegex)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
