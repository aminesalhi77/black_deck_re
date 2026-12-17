namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestSelectCardSkin : BaseRequest<DataRequestSelectCardSkin, DataRequestSelectCardSkinResult>
{
	[CompilerGenerated]
	private readonly string <CardId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly string <CardSkinId>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly bool <IsDefault>k__BackingField; //Field offset: 0x58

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

	public bool IsDefault
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataRequestSelectCardSkin(string cardId, string cardSkinId, bool isDefault) { }

	[CompilerGenerated]
	public string get_CardId() { }

	[CompilerGenerated]
	public string get_CardSkinId() { }

	[CompilerGenerated]
	public bool get_IsDefault() { }

}

