namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class CsvReader
{
	[Nullable(0)]
	private class Lines
	{
		private int _index; //Field offset: 0x10
		private readonly String[] _lines; //Field offset: 0x18

		public int Current
		{
			 get { } //Length: 8
		}

		public Lines(String[] lines) { }

		public int get_Current() { }

		public void GotoPreviousLine() { }

		public string ReadLine() { }

	}

	private const char DefaultSeparator = '\u2C'; //Field offset: 0x0
	[CompilerGenerated]
	private readonly String[] <Header>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Offset>k__BackingField; //Field offset: 0x18
	private readonly List<String[]> _content; //Field offset: 0x20
	private readonly Dictionary<String, Int32> _headerIndex; //Field offset: 0x28
	private StringBuilder _tmpStringBuilder; //Field offset: 0x30

	public int Count
	{
		 get { } //Length: 72
	}

	public String[] Header
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int Offset
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CsvReader(string text, string headerContain = null, char separator = ,) { }

	public CsvReader(String[] lines, string headerContain = null, char separator = ,) { }

	public int get_Count() { }

	[CompilerGenerated]
	public String[] get_Header() { }

	[CompilerGenerated]
	public int get_Offset() { }

	public string GetAsCsv(int line, char separator = ,) { }

	public string GetCell(int column, int line) { }

	public string GetJoinedLine(int line, char separator = ,) { }

	public String[] GetLine(int line) { }

	public void GetLine(int line, Dictionary<String, String> output) { }

	public void GetLine(int line, List<String> output) { }

	public bool GetValueBoolean(int line, string name) { }

	public float GetValueFloat(int line, string name) { }

	public int GetValueInt(int line, string name) { }

	public string GetValueString(int line, string name) { }

	public string GetValueString(int line, string name, out int index) { }

	public string GetValueStringTrim(int line, string name) { }

	private string JoinLine(String[] row, char separator = ,) { }

	private bool SplitLine(Lines reader, char separatorChar, List<String> output) { }

}

