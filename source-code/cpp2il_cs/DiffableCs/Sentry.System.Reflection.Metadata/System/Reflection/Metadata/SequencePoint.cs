namespace System.Reflection.Metadata;

[DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
[IsReadOnly]
internal struct SequencePoint : IEquatable<SequencePoint>
{
	[CompilerGenerated]
	private readonly DocumentHandle <Document>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <Offset>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private readonly int <StartLine>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly int <EndLine>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private readonly int <StartColumn>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <EndColumn>k__BackingField; //Field offset: 0x14

	public DocumentHandle Document
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int EndColumn
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int EndLine
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int Offset
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int StartColumn
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int StartLine
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal SequencePoint(DocumentHandle document, int offset) { }

	internal SequencePoint(DocumentHandle document, int offset, int startLine, ushort startColumn, int endLine, ushort endColumn) { }

	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	public override bool Equals(SequencePoint other) { }

	[CompilerGenerated]
	public DocumentHandle get_Document() { }

	[CompilerGenerated]
	public int get_EndColumn() { }

	[CompilerGenerated]
	public int get_EndLine() { }

	[CompilerGenerated]
	public int get_Offset() { }

	[CompilerGenerated]
	public int get_StartColumn() { }

	[CompilerGenerated]
	public int get_StartLine() { }

	public virtual int GetHashCode() { }

}

