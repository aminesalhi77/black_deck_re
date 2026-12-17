namespace System.Diagnostics.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class ILReader
{
	private static OpCode[] singleByteOpCode; //Field offset: 0x0
	private static OpCode[] doubleByteOpCode; //Field offset: 0x8
	private readonly Byte[] _cil; //Field offset: 0x10
	private int ptr; //Field offset: 0x18
	[CompilerGenerated]
	private OpCode <OpCode>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private int <MetadataToken>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[Nullable(2)]
	private MemberInfo <Operand>k__BackingField; //Field offset: 0x28

	public private int MetadataToken
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private OpCode OpCode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Nullable(2)]
	public private MemberInfo Operand
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		private set { } //Length: 8
	}

	private static ILReader() { }

	public ILReader(Byte[] cil) { }

	[CompilerGenerated]
	public int get_MetadataToken() { }

	[CompilerGenerated]
	public OpCode get_OpCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public MemberInfo get_Operand() { }

	private static FieldInfo[] GetOpCodeFields() { }

	public bool Read(MethodBase methodInfo) { }

	private byte ReadByte() { }

	private int ReadInt() { }

	private OpCode ReadOpCode() { }

	private MemberInfo ReadOperand(OpCode code, MethodBase methodInfo) { }

	[CompilerGenerated]
	private void set_MetadataToken(int value) { }

	[CompilerGenerated]
	private void set_OpCode(OpCode value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	private void set_Operand(MemberInfo value) { }

}

