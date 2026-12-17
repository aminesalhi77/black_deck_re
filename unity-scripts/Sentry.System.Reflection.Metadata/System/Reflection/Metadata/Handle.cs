namespace System.Reflection.Metadata;

internal readonly struct Handle : IEquatable<Handle>
{
	private readonly int _value = 0;

	private readonly byte _vType = 0;

	public static readonly ModuleDefinitionHandle ModuleDefinition;

	public static readonly AssemblyDefinitionHandle AssemblyDefinition;

	internal int RowId => 0;

	internal uint Type => 0u;

	internal byte VType => 0;

	public HandleKind Kind => HandleKind.ModuleDefinition;

	internal static Handle FromVToken(uint vToken)
	{
		return default;
	}

	internal Handle(byte vType, int value)
	{
	}

	public override bool Equals(object? obj)
	{
		return false;
	}

	public bool Equals(Handle other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
