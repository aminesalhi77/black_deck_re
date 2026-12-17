namespace System;

[IsReadOnly]
public struct SequencePosition : IEquatable<SequencePosition>
{
	private readonly object _object; //Field offset: 0x0
	private readonly int _integer; //Field offset: 0x8

	public SequencePosition(object object, int integer) { }

	public override bool Equals(SequencePosition other) { }

	public virtual bool Equals(object obj) { }

	public virtual int GetHashCode() { }

	public int GetInteger() { }

	public object GetObject() { }

}

