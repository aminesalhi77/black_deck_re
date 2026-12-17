namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class DataRedirect : IDataRedirect
{
	[SerializeField]
	private RedirectZone redirectZone; //Field offset: 0x10
	[SerializeField]
	private List<RedirectType> redirectTypes; //Field offset: 0x18

	public override IReadOnlyList<RedirectType> RedirectTypes
	{
		 get { } //Length: 8
	}

	public override RedirectZone RedirectZone
	{
		 get { } //Length: 8
	}

	public DataRedirect(RedirectZone redirectZone, List<RedirectType> redirectTypes) { }

	public override IReadOnlyList<RedirectType> get_RedirectTypes() { }

	public override RedirectZone get_RedirectZone() { }

}

