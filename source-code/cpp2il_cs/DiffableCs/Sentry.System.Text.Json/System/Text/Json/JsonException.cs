namespace System.Text.Json;

[Nullable(0)]
[NullableContext(2)]
internal class JsonException : Exception
{
	internal string _message; //Field offset: 0x90
	[CompilerGenerated]
	private bool <AppendPathInformation>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private Nullable<Int64> <LineNumber>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private Nullable<Int64> <BytePositionInLine>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private string <Path>k__BackingField; //Field offset: 0xC0

	internal bool AppendPathInformation
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	public internal Nullable<Int64> BytePositionInLine
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public internal Nullable<Int64> LineNumber
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[Nullable(1)]
	public virtual string Message
	{
		[NullableContext(1)]
		 get { } //Length: 24
	}

	public internal string Path
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public JsonException(string message, string path, Nullable<Int64> lineNumber, Nullable<Int64> bytePositionInLine) { }

	public JsonException(string message, Exception innerException) { }

	public JsonException(string message) { }

	public JsonException() { }

	[NullableContext(1)]
	protected JsonException(SerializationInfo info, StreamingContext context) { }

	[CompilerGenerated]
	internal bool get_AppendPathInformation() { }

	[CompilerGenerated]
	public Nullable<Int64> get_BytePositionInLine() { }

	[CompilerGenerated]
	public Nullable<Int64> get_LineNumber() { }

	[NullableContext(1)]
	public virtual string get_Message() { }

	[CompilerGenerated]
	public string get_Path() { }

	[NullableContext(1)]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[CompilerGenerated]
	internal void set_AppendPathInformation(bool value) { }

	[CompilerGenerated]
	internal void set_BytePositionInLine(Nullable<Int64> value) { }

	[CompilerGenerated]
	internal void set_LineNumber(Nullable<Int64> value) { }

	[CompilerGenerated]
	internal void set_Path(string value) { }

	internal void SetMessage(string message) { }

}

