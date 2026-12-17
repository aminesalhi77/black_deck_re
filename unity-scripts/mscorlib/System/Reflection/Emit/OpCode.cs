using System.Runtime.InteropServices;

namespace System.Reflection.Emit;

[ComVisible(true)]
public readonly struct OpCode : IEquatable<OpCode>
{
	internal readonly byte op1 = 0;

	internal readonly byte op2 = 0;

	private readonly byte push = 0;

	private readonly byte pop = 0;

	private readonly byte size = 0;

	private readonly byte type = 0;

	private readonly byte args = 0;

	private readonly byte flow = 0;

	public string Name => null;

	public int Size => 0;

	public OpCodeType OpCodeType => OpCodeType.Annotation;

	public OperandType OperandType => OperandType.InlineBrTarget;

	public short Value => 0;

	internal OpCode(int p, int q)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(OpCode obj)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}
