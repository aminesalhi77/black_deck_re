namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestArenaCheckMailDefense : BaseRequest<DataRequestArenaCheckMailDefense, DataResultArenaCheckMailDefense>
{
	public List<NetworkMail> Mails; //Field offset: 0x48

	public DataRequestArenaCheckMailDefense() { }

}

