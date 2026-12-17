namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class CheatUnlockDungeonRequest : BaseRequest<CheatUnlockDungeonRequest, CheatUnlockDungeonResult>
{
	public string DungeonId; //Field offset: 0x48

	[JsonConstructor]
	public CheatUnlockDungeonRequest() { }

	public CheatUnlockDungeonRequest(string dungeonId) { }

}

