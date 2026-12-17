namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class DataRequestGuildLeave : BaseRequest<DataRequestGuildLeave, DataResultGuildLeave>
{
	public bool IsSelfLeave; //Field offset: 0x48

	[JsonConstructor]
	public DataRequestGuildLeave() { }

	public DataRequestGuildLeave(bool isSelfLeave) { }

}

