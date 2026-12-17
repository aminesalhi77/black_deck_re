namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestResetCardSkin : BaseRequest<DataRequestResetCardSkin, DataRequestResetCardSkinResult>
{
	[CompilerGenerated]
	private readonly string <CardId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly string <SkinId>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly int <Price>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ResourceType <PriceResource>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<ResourceType, Int32> <ReturnResources>k__BackingField; //Field offset: 0x60

	public string CardId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int Price
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ResourceType PriceResource
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyDictionary<ResourceType, Int32> ReturnResources
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string SkinId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataRequestResetCardSkin(string cardId, string skinId, int price, ResourceType priceResource, IReadOnlyDictionary<ResourceType, Int32> returnResources) { }

	[CompilerGenerated]
	public string get_CardId() { }

	[CompilerGenerated]
	public int get_Price() { }

	[CompilerGenerated]
	public ResourceType get_PriceResource() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<ResourceType, Int32> get_ReturnResources() { }

	[CompilerGenerated]
	public string get_SkinId() { }

}

