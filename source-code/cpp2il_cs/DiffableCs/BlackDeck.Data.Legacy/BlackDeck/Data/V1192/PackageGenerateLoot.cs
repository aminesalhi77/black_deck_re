namespace BlackDeck.Data.V1192;

[Nullable(0)]
[NullableContext(1)]
public sealed class PackageGenerateLoot
{
	[JsonProperty("Loot")]
	public List<DataModelItem> Loot; //Field offset: 0x10

	public PackageGenerateLoot() { }

	public PackageGenerateLoot(List<DataModelItem> loot) { }

	public PackageGenerateLoot(PackageGenerateLoot packageGenerate) { }

}

