namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class ArenaLeagueElement : PoolElement
{
	[SerializeField]
	private ArenaLeagueIcon leagueIcon; //Field offset: 0x50
	[SerializeField]
	private TMP_Text leagueName; //Field offset: 0x58
	[SerializeField]
	private TMP_Text leagueCups; //Field offset: 0x60
	[SerializeField]
	private GameObject fx; //Field offset: 0x68
	[SerializeField]
	private ArenaLeagueInfo arenaLeagueInfo; //Field offset: 0x70
	[SerializeField]
	private GameObject bgState; //Field offset: 0x78
	[CompilerGenerated]
	private string <LeagueId>k__BackingField; //Field offset: 0x80
	private IFeatureArena _featureArena; //Field offset: 0x88

	public private string LeagueId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ArenaLeagueElement() { }

	[CompilerGenerated]
	public string get_LeagueId() { }

	public virtual void ResetElement() { }

	[CompilerGenerated]
	private void set_LeagueId(string value) { }

	internal void Setup(IConfigArenaLeague leagueCfg, bool isBgState = false) { }

}

