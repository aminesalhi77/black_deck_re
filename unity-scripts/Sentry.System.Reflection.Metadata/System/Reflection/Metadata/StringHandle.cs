namespace System.Reflection.Metadata;

internal readonly struct StringHandle : IEquatable<StringHandle>
{
	private readonly uint _value = 0u;

	private StringHandle(uint value)
	{
	}

	internal static StringHandle FromOffset(int heapOffset)
	{
		return default;
	}

	internal int GetHeapOffset()
	{
		return 0;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(StringHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
