namespace Microsoft.Extensions.Logging;

[Nullable(0)]
[NullableContext(1)]
internal sealed class LogValuesFormatter
{
	private static readonly Char[] FormatDelimiters; //Field offset: 0x0
	private readonly string _format; //Field offset: 0x10
	private readonly List<String> _valueNames; //Field offset: 0x18
	[CompilerGenerated]
	private string <OriginalFormat>k__BackingField; //Field offset: 0x20

	public private string OriginalFormat
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public List<String> ValueNames
	{
		 get { } //Length: 8
	}

	private static LogValuesFormatter() { }

	public LogValuesFormatter(string format) { }

	private static int FindBraceIndex(string format, char brace, int startIndex, int endIndex) { }

	private static int FindIndexOfAny(string format, Char[] chars, int startIndex, int endIndex) { }

	internal string Format() { }

	internal string Format(object arg0) { }

	[NullableContext(2)]
	internal string Format(object arg0, object arg1) { }

	[NullableContext(2)]
	internal string Format(object arg0, object arg1, object arg2) { }

	private object FormatArgument(object value) { }

	[CompilerGenerated]
	public string get_OriginalFormat() { }

	public List<String> get_ValueNames() { }

	[CompilerGenerated]
	private void set_OriginalFormat(string value) { }

}

