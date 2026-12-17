using System.Collections.Generic;

namespace Facebook.Unity;

public class UserAgeRange
{
	public long Min { get; private set; }

	public long Max { get; private set; }

	internal UserAgeRange(long min, long max)
	{
	}

	internal static UserAgeRange AgeRangeFromDictionary(IDictionary<string, string> dictionary)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}
}
