namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public class ReadLetterRequest : BaseRequest<ReadLetterRequest, ReadLetterRequestResult>
{
	public ulong LetterId; //Field offset: 0x48

	[JsonConstructor]
	public ReadLetterRequest() { }

	public ReadLetterRequest(ulong letterId) { }

}

