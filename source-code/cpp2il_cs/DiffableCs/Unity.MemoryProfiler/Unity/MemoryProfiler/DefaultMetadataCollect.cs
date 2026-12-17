namespace Unity.MemoryProfiler;

internal class DefaultMetadataCollect : MetadataCollect
{

	public DefaultMetadataCollect() { }

	[NullableContext(1)]
	public virtual void CollectMetadata(MemorySnapshotMetadata data) { }

}

