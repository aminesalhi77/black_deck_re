namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestResetCardFoil : BaseRequest<DataRequestResetCardFoil, DataResultResetCardFoil>, IHasSourceData
{
	public string CardId; //Field offset: 0x48
	[CompilerGenerated]
	private readonly SourceData <Source>k__BackingField; //Field offset: 0x50

	public override SourceData Source
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	[JsonConstructor]
	public DataRequestResetCardFoil() { }

	public DataRequestResetCardFoil(string cardId, SourceData source) { }

	[CompilerGenerated]
	public override SourceData get_Source() { }

}

