namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class CheatChangeGuildWarJoinDateRequest : BaseRequest<CheatChangeGuildWarJoinDateRequest, CheatChangeGuildWarJoinDateResult>
{
	public long JoinDateTicks; //Field offset: 0x48

	[JsonConstructor]
	public CheatChangeGuildWarJoinDateRequest() { }

	public CheatChangeGuildWarJoinDateRequest(long joinDateTicks) { }

}

