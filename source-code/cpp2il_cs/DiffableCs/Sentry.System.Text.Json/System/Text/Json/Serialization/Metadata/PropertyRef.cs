namespace System.Text.Json.Serialization.Metadata;

[IsReadOnly]
internal struct PropertyRef
{
	public readonly ulong Key; //Field offset: 0x0
	public readonly JsonPropertyInfo Info; //Field offset: 0x8
	public readonly Byte[] NameFromJson; //Field offset: 0x10

}

