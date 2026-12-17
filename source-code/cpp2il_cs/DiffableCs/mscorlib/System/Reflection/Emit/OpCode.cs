namespace System.Reflection.Emit;

[ComVisible(True)]
[IsReadOnly]
public struct OpCode : IEquatable<OpCode>
{
	internal readonly byte op1; //Field offset: 0x0
	internal readonly byte op2; //Field offset: 0x1
	private readonly byte push; //Field offset: 0x2
	private readonly byte pop; //Field offset: 0x3
	private readonly byte size; //Field offset: 0x4
	private readonly byte type; //Field offset: 0x5
	private readonly byte args; //Field offset: 0x6
	private readonly byte flow; //Field offset: 0x7

	public string Name
	{
		 get { } //Length: 164
	}

	public OpCodeType OpCodeType
	{
		 get { } //Length: 8
	}

	public OperandType OperandType
	{
		 get { } //Length: 8
	}

	public int Size
	{
		 get { } //Length: 8
	}

	public short Value
	{
		 get { } //Length: 36
	}

	internal OpCode(int p, int q) { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(OpCode obj) { }

	public string get_Name() { }

	public OpCodeType get_OpCodeType() { }

	public OperandType get_OperandType() { }

	public int get_Size() { }

	public short get_Value() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

}

