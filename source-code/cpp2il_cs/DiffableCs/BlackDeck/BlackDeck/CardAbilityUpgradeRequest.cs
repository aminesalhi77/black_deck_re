namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class CardAbilityUpgradeRequest : BaseRequest<CardAbilityUpgradeRequest, CardAbilityUpgradeResult>
{
	public string TargetCard; //Field offset: 0x48
	public IReadOnlyList<String> SacrificeCardIds; //Field offset: 0x50
	public IReadOnlyDictionary<ResourceType, Int32> SacrificeResources; //Field offset: 0x58

	public CardAbilityUpgradeRequest() { }

}

