namespace System.Reflection.Metadata;

internal readonly struct AssemblyDefinitionHandle : IEquatable<AssemblyDefinitionHandle>
{
	private readonly int _rowId = 0;

	internal AssemblyDefinitionHandle(int rowId)
	{
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(AssemblyDefinitionHandle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
