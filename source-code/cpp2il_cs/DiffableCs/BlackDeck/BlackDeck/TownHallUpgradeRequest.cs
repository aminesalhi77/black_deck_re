namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class TownHallUpgradeRequest : BaseRequest<TownHallUpgradeRequest, TownHallUpgradeResult>
{
	public IReadOnlyDictionary<ResourceType, Int32> UpgradePrice; //Field offset: 0x48
	public FractionType FractionType; //Field offset: 0x50

	public TownHallUpgradeRequest() { }

}

