namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
public class ConversionResponseData
{
	public ConversionConfig config; //Field offset: 0x10
	public ConversionSKADValues[] skadValues; //Field offset: 0x18
	public SKCommand[] commands; //Field offset: 0x20

	public ConversionResponseData() { }

}

