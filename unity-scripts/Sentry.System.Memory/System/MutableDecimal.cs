namespace System;

internal struct MutableDecimal
{
	public uint Flags;

	public uint High;

	public uint Low;

	public uint Mid;

	public bool IsNegative => false;

	public int Scale => 0;
}
