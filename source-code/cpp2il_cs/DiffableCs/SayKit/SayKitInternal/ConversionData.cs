namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class ConversionData
{
	public ConversionConfig config; //Field offset: 0x10
	public List<ConversionSKADValues> skadValues; //Field offset: 0x18
	public List<String> commandHashes; //Field offset: 0x20

	public ConversionData() { }

}

