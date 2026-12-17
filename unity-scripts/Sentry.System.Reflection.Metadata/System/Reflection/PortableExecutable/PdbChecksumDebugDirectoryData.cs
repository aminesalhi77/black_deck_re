using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace System.Reflection.PortableExecutable;

internal readonly struct PdbChecksumDebugDirectoryData
{
	[CompilerGenerated]
	private readonly string AlgorithmName__BackingField;

	public string AlgorithmName
	{
		[CompilerGenerated]
		get
		{
			return AlgorithmName__BackingField;
		}
	}

	public ImmutableArray<byte> Checksum { get; }

	internal PdbChecksumDebugDirectoryData(string algorithmName, ImmutableArray<byte> checksum)
	{
		AlgorithmName = null;
		Checksum = default;
	}
}
