namespace UnityEngine.Localization.SmartFormat.Utilities;

[Nullable(0)]
[NullableContext(1)]
public class FormatDelegate : IFormattable
{
	private readonly Func<String, String> getFormat1; //Field offset: 0x10
	private readonly Func<String, IFormatProvider, String> getFormat2; //Field offset: 0x18

	public FormatDelegate(Func<String, String> getFormat) { }

	public FormatDelegate(Func<String, IFormatProvider, String> getFormat) { }

	public override string ToString(string format, IFormatProvider formatProvider) { }

}

