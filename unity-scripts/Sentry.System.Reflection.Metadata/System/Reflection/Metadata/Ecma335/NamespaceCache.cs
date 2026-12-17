namespace System.Reflection.Metadata.Ecma335;

internal class NamespaceCache
{
	private readonly MetadataReader _metadataReader;

	private readonly object _namespaceTableAndListLock;

	internal NamespaceCache(MetadataReader reader)
	{
	}
}
