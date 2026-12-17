namespace UnityEngine.Localization.SmartFormat;

[Nullable(0)]
[NullableContext(1)]
internal class SmartFormatterLiteralCharacterExtractor : SmartFormatter
{
	private IEnumerable<Char> m_Characters; //Field offset: 0x40

	public SmartFormatterLiteralCharacterExtractor(SmartFormatter parent) { }

	public IEnumerable<Char> ExtractLiteralsCharacters(string value) { }

	public virtual void Format(FormattingInfo formattingInfo) { }

}

