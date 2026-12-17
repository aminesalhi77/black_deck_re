namespace UnityEngine.Localization.SmartFormat.Extensions;

[Nullable(0)]
[NullableContext(1)]
public class PluralLocalizationFormatter : FormatterBase, IFormatterLiteralExtractor
{
	[SerializeField]
	private string m_DefaultTwoLetterISOLanguageName; //Field offset: 0x18
	private PluralRuleDelegate m_DefaultPluralRule; //Field offset: 0x20

	public virtual String[] DefaultNames
	{
		 get { } //Length: 240
	}

	public string DefaultTwoLetterISOLanguageName
	{
		 get { } //Length: 8
		 set { } //Length: 132
	}

	public PluralLocalizationFormatter() { }

	public virtual String[] get_DefaultNames() { }

	public string get_DefaultTwoLetterISOLanguageName() { }

	protected override PluralRuleDelegate GetPluralRule(IFormattingInfo formattingInfo) { }

	public void set_DefaultTwoLetterISOLanguageName(string value) { }

	public virtual bool TryEvaluateFormat(IFormattingInfo formattingInfo) { }

	public override void WriteAllLiterals(IFormattingInfo formattingInfo) { }

}

