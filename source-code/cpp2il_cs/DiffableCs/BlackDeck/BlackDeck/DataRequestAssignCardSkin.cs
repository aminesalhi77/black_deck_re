namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestAssignCardSkin : BaseRequest<DataRequestAssignCardSkin, DataRequestAssignCardSkinResult>
{
	[CompilerGenerated]
	private readonly string <CardId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly string <CardSkinId>k__BackingField; //Field offset: 0x50

	public string CardId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string CardSkinId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataRequestAssignCardSkin(string cardId, string cardSkinId) { }

	[CompilerGenerated]
	public string get_CardId() { }

	[CompilerGenerated]
	public string get_CardSkinId() { }

}

