namespace System.Reflection.Metadata;

[Nullable(0)]
[NullableContext(1)]
internal class MetadataStringDecoder
{
	[CompilerGenerated]
	private static readonly MetadataStringDecoder <DefaultUTF8>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Encoding <Encoding>k__BackingField; //Field offset: 0x10

	public static MetadataStringDecoder DefaultUTF8
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	public Encoding Encoding
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static MetadataStringDecoder() { }

	public MetadataStringDecoder(Encoding encoding) { }

	[CompilerGenerated]
	public static MetadataStringDecoder get_DefaultUTF8() { }

	[CompilerGenerated]
	public Encoding get_Encoding() { }

	[NullableContext(0)]
	public override string GetString(Byte* bytes, int byteCount) { }

}

