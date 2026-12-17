namespace System;

public readonly struct SequencePosition(object @object, int integer) : IEquatable<SequencePosition>
{
	private readonly object _object = null;

	private readonly int _integer = 0;

	public object GetObject()
	{
		return null;
	}

	public int GetInteger()
	{
		return 0;
	}

	public bool Equals(SequencePosition other)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
