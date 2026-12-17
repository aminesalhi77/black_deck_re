namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class GodsDeckEquipUnEquipRequest : BaseRequest<GodsDeckEquipUnEquipRequest, GodsDeckEquipUnEquipRequestResult>
{
	public string DeckSid; //Field offset: 0x48
	public Dictionary<DeckCardEquipUnEquip, List`1<String>> ChangedCardsMap; //Field offset: 0x50
	public List<String> AllCardIds; //Field offset: 0x58
	public BigNumber PreviousDeckPower; //Field offset: 0x60

	public GodsDeckEquipUnEquipRequest() { }

}

