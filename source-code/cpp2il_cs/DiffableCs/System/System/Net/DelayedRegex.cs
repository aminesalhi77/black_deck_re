namespace System.Net;

internal class DelayedRegex
{
	private Regex _AsRegex; //Field offset: 0x10
	private string _AsString; //Field offset: 0x18

	internal Regex AsRegex
	{
		internal get { } //Length: 176
	}

	internal DelayedRegex(string regexString) { }

	internal DelayedRegex(Regex regex) { }

	internal Regex get_AsRegex() { }

	public virtual string ToString() { }

}

