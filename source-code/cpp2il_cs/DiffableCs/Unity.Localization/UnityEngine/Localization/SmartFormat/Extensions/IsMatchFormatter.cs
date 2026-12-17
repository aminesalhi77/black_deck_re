namespace UnityEngine.Localization.SmartFormat.Extensions;

[Nullable(0)]
[NullableContext(1)]
public class IsMatchFormatter : FormatterBase, IFormatterLiteralExtractor
{
	[CompilerGenerated]
	private RegexOptions <RegexOptions>k__BackingField; //Field offset: 0x18

	public virtual String[] DefaultNames
	{
		 get { } //Length: 136
	}

	public RegexOptions RegexOptions
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public IsMatchFormatter() { }

	public virtual String[] get_DefaultNames() { }

	[CompilerGenerated]
	public RegexOptions get_RegexOptions() { }

	[CompilerGenerated]
	public void set_RegexOptions(RegexOptions value) { }

	public virtual bool TryEvaluateFormat(IFormattingInfo formattingInfo) { }

	public override void WriteAllLiterals(IFormattingInfo formattingInfo) { }

}

