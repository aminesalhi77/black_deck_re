namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DeckEquipUnEquipRequest : BaseRequest<DeckEquipUnEquipRequest, DeckEquipUnEquipRequestResult>
{
	public string DeckSid; //Field offset: 0x48
	public bool IsActive; //Field offset: 0x50
	public string LeaderId; //Field offset: 0x58
	public Dictionary<DeckCardEquipUnEquip, List`1<String>> ChangedCardsMap; //Field offset: 0x60
	public bool IsFrozenDeck; //Field offset: 0x68
	public List<String> AllUnitCardIds; //Field offset: 0x70

	public DeckEquipUnEquipRequest() { }

}

