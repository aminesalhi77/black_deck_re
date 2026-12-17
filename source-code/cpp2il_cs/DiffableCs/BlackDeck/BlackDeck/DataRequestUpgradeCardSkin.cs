namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestUpgradeCardSkin : BaseRequest<DataRequestUpgradeCardSkin, DataRequestUpgradeCardSkinResult>
{
	[CompilerGenerated]
	private readonly string <CardId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly string <CardSkinId>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<ResourceType, Int32> <PriceDict>k__BackingField; //Field offset: 0x58

	public string CardId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string CardSkinId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyDictionary<ResourceType, Int32> PriceDict
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataRequestUpgradeCardSkin(string cardId, string cardSkinId, IReadOnlyDictionary<ResourceType, Int32> priceDict) { }

	[CompilerGenerated]
	public string get_CardId() { }

	[CompilerGenerated]
	public string get_CardSkinId() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<ResourceType, Int32> get_PriceDict() { }

}

