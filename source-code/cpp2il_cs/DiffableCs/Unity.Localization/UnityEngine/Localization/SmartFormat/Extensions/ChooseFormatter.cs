namespace UnityEngine.Localization.SmartFormat.Extensions;

[Nullable(0)]
[NullableContext(1)]
public class ChooseFormatter : FormatterBase, IFormatterLiteralExtractor
{
	[SerializeField]
	private char m_SplitChar; //Field offset: 0x18

	public virtual String[] DefaultNames
	{
		 get { } //Length: 188
	}

	public char SplitChar
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ChooseFormatter() { }

	private static Format DetermineChosenFormat(IFormattingInfo formattingInfo, IList<Format> choiceFormats, String[] chooseOptions) { }

	public virtual String[] get_DefaultNames() { }

	public char get_SplitChar() { }

	public void set_SplitChar(char value) { }

	public virtual bool TryEvaluateFormat(IFormattingInfo formattingInfo) { }

	public override void WriteAllLiterals(IFormattingInfo formattingInfo) { }

}

