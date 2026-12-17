namespace System.Diagnostics.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class PortablePdbReader : IDisposable
{
	private readonly Dictionary<String, MetadataReaderProvider> _cache; //Field offset: 0x10

	public PortablePdbReader() { }

	public override void Dispose() { }

	private MetadataReader GetMetadataReader(string assemblyPath) { }

	private static string GetPdbPath(string assemblyPath) { }

	private static bool IsPortable(string pdbPath) { }

	public void PopulateStackFrame(StackFrame frameInfo, MethodBase method, int IlOffset, out string fileName, out int row, out int column) { }

}

