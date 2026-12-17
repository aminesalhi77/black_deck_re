namespace System.Text.Json.Serialization.Metadata;

internal readonly struct PropertyRef
{
	public readonly ulong Key;

	public readonly JsonPropertyInfo Info;

	public readonly byte[] NameFromJson;
}
