namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class CheatAddResourceRequest : BaseRequest<CheatAddResourceRequest, CheatAddResourceResult>
{
	public Dictionary<ResourceType, Int32> Items; //Field offset: 0x48
	public string ActiveBattlePassEventId; //Field offset: 0x50

	public CheatAddResourceRequest() { }

}

