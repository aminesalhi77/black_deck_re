namespace BlackDeck.Feature;

[Nullable(0)]
[NullableContext(2)]
public class PriceFormat
{
	[CompilerGenerated]
	private IFormatProvider <FormatProvider>k__BackingField; //Field offset: 0x10

	public private IFormatProvider FormatProvider
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public PriceFormat() { }

	[CompilerGenerated]
	public IFormatProvider get_FormatProvider() { }

	public void InitCultureInfo(string isoCurrencyCode) { }

	[CompilerGenerated]
	private void set_FormatProvider(IFormatProvider value) { }

	[NullableContext(1)]
	public bool TryFormatPrice(float price, out string stringValue) { }

	[NullableContext(1)]
	public bool TryFormatPrice(decimal price, out string stringValue) { }

}

