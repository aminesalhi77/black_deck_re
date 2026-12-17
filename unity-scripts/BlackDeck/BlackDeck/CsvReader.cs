using System.Collections.Generic;
using System.Text;

namespace BlackDeck;

public class CsvReader
{
	private class Lines
	{
		private int _index;

		private readonly string[] _lines;

		public int Current => 0;

		public Lines(string[] lines)
		{
		}

		public string ReadLine()
		{
			return null;
		}

		public void GotoPreviousLine()
		{
		}
	}

	private const char DefaultSeparator = ',';

	private readonly List<string[]> _content;

	private readonly Dictionary<string, int> _headerIndex;

	private StringBuilder _tmpStringBuilder;

	public string[] Header { get; }

	public int Count => 0;

	public int Offset { get; }

	public CsvReader(string text, string headerContain = null, char separator = ',')
	{
	}

	public CsvReader(string[] lines, string headerContain = null, char separator = ',')
	{
	}

	public string[] GetLine(int line)
	{
		return null;
	}

	public void GetLine(int line, Dictionary<string, string> output)
	{
	}

	public void GetLine(int line, List<string> output)
	{
	}

	public string GetCell(int column, int line)
	{
		return null;
	}

	public string GetValueString(int line, string name)
	{
		return null;
	}

	public string GetValueString(int line, string name, out int index)
	{
		index = default;
		return null;
	}

	public string GetValueStringTrim(int line, string name)
	{
		return null;
	}

	public bool GetValueBoolean(int line, string name)
	{
		return false;
	}

	public int GetValueInt(int line, string name)
	{
		return 0;
	}

	public float GetValueFloat(int line, string name)
	{
		return 0f;
	}

	public string GetJoinedLine(int line, char separator = ',')
	{
		return null;
	}

	public string GetAsCsv(int line, char separator = ',')
	{
		return null;
	}

	private bool SplitLine(Lines reader, char separatorChar, List<string> output)
	{
		return false;
	}

	private string JoinLine(string[] row, char separator = ',')
	{
		return null;
	}
}
