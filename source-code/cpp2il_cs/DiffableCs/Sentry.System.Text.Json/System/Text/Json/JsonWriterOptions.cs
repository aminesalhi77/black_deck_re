namespace System.Text.Json;

[Nullable(0)]
[NullableContext(2)]
internal struct JsonWriterOptions
{
	private int _optionsMask; //Field offset: 0x0
	[CompilerGenerated]
	private JavaScriptEncoder <Encoder>k__BackingField; //Field offset: 0x8

	public JavaScriptEncoder Encoder
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool Indented
	{
		 get { } //Length: 12
		 set { } //Length: 16
	}

	internal bool IndentedOrNotSkipValidation
	{
		internal get { } //Length: 16
	}

	public bool SkipValidation
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	[CompilerGenerated]
	[IsReadOnly]
	public JavaScriptEncoder get_Encoder() { }

	public bool get_Indented() { }

	internal bool get_IndentedOrNotSkipValidation() { }

	public bool get_SkipValidation() { }

	[CompilerGenerated]
	public void set_Encoder(JavaScriptEncoder value) { }

	public void set_Indented(bool value) { }

	public void set_SkipValidation(bool value) { }

}

