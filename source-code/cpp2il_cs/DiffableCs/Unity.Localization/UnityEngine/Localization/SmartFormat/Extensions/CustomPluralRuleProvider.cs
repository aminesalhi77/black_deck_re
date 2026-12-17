namespace UnityEngine.Localization.SmartFormat.Extensions;

[Nullable(0)]
[NullableContext(1)]
public class CustomPluralRuleProvider : IFormatProvider
{
	private readonly PluralRuleDelegate _pluralRule; //Field offset: 0x10

	public CustomPluralRuleProvider(PluralRuleDelegate pluralRule) { }

	public override object GetFormat(Type formatType) { }

	public PluralRuleDelegate GetPluralRule() { }

}

