namespace System.Reflection.Metadata;

internal readonly struct MethodDefinitionHandle : IEquatable<MethodDefinitionHandle>
{
	private readonly int _rowId = 0;

	private MethodDefinitionHandle(int rowId)
	{
	}

	internal static MethodDefinitionHandle FromRowId(int rowId)
	{
		return default;
	}

	public static explicit operator MethodDefinitionHandle(Handle handle)
	{
		return default;
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(MethodDefinitionHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public MethodDebugInformationHandle ToDebugInformationHandle()
	{
		return default;
	}
}
