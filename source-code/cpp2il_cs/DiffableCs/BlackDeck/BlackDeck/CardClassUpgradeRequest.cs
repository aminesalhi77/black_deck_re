namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class CardClassUpgradeRequest : BaseRequest<CardClassUpgradeRequest, CardClassUpgradeRequestResult>, IHasSourceData
{
	public CardClassType CardClass; //Field offset: 0x48
	[CompilerGenerated]
	private readonly SourceData <Source>k__BackingField; //Field offset: 0x50

	public override SourceData Source
	{
		[CompilerGenerated]
		 get { } //Length: 12
	}

	[JsonConstructor]
	public CardClassUpgradeRequest() { }

	public CardClassUpgradeRequest(SourceData source, CardClassType cardClass) { }

	[CompilerGenerated]
	public override SourceData get_Source() { }

}

