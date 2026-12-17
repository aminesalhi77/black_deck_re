namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DeleteLettersRequest : BaseRequest<DeleteLettersRequest, DeleteLettersRequestResult>
{
	public IReadOnlyList<UInt64> LettersIds; //Field offset: 0x48

	[JsonConstructor]
	public DeleteLettersRequest() { }

	public DeleteLettersRequest(IReadOnlyList<UInt64> lettersIds) { }

}

