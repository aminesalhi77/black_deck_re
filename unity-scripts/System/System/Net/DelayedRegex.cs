using System.Text.RegularExpressions;

namespace System.Net;

[Serializable]
internal class DelayedRegex
{
	private Regex _AsRegex;

	private string _AsString;

	internal Regex AsRegex => null;

	internal DelayedRegex(string regexString)
	{
	}

	internal DelayedRegex(Regex regex)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
