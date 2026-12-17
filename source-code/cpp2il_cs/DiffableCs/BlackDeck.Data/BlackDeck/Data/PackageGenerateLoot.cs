namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class PackageGenerateLoot : DataModelBase, IPackageGenerateLoot
{
	[JsonProperty("Loot")]
	public List<DataModelItem> Loot; //Field offset: 0x10

	[JsonIgnore]
	private override IReadOnlyList<IDataModelItem> BlackDeck.IPackageGenerateLoot.Loot
	{
		private get { } //Length: 8
	}

	[JsonIgnore]
	[ProtoMember(1, Name = "Loot")]
	public List<DataModelItem> LootProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public PackageGenerateLoot() { }

	public PackageGenerateLoot(List<DataModelItem> loot) { }

	public PackageGenerateLoot(PackageGenerateLoot packageGenerate) { }

	private override IReadOnlyList<IDataModelItem> BlackDeck.IPackageGenerateLoot.get_Loot() { }

	public List<DataModelItem> get_LootProto() { }

	public void set_LootProto(List<DataModelItem> value) { }

}

