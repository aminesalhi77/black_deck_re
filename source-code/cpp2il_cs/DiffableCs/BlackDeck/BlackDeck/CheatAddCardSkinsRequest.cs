namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class CheatAddCardSkinsRequest : BaseRequest<CheatAddCardSkinsRequest, CheatAddCardSkinsRequestResult>
{
	[CompilerGenerated]
	private readonly IReadOnlyList<String> <CardSkinsIds>k__BackingField; //Field offset: 0x48

	public IReadOnlyList<String> CardSkinsIds
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CheatAddCardSkinsRequest(IReadOnlyList<String> cardSkinsIds) { }

	[CompilerGenerated]
	public IReadOnlyList<String> get_CardSkinsIds() { }

}

