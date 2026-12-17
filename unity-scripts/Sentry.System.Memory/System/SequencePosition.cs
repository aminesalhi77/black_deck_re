using System.ComponentModel;

namespace System;

internal readonly struct SequencePosition(object @object, int integer) : IEquatable<SequencePosition>
{
	private readonly object _object = null;

	private readonly int _integer = 0;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public object GetObject()
	{
		return null;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public int GetInteger()
	{
		return 0;
	}

	public bool Equals(SequencePosition other)
	{
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override bool Equals(object obj)
	{
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override int GetHashCode()
	{
		return 0;
	}
}
