namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
[ProtoContract]
public sealed class DataRootModelShop : DataRootModelBase
{
	[JsonProperty("Packs")]
	public List<DataModelShopPack> Packs; //Field offset: 0x10

	[JsonIgnore]
	[ProtoMember(1, Name = "Packs")]
	public List<DataModelShopPack> PacksProto
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public DataRootModelShop() { }

	public List<DataModelShopPack> get_PacksProto() { }

	public void set_PacksProto(List<DataModelShopPack> value) { }

}

