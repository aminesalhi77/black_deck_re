namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ConditionItem : PoolElement
{
	[SerializeField]
	private DownloadImage icon; //Field offset: 0x50
	[SerializeField]
	private TMP_Text label; //Field offset: 0x58
	[SerializeField]
	private ArenaLeagueIcon arenaLeagueIcon; //Field offset: 0x60
	[SerializeField]
	private TMP_Text arenaLeagueLabel; //Field offset: 0x68

	public ConditionItem() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigStatisticCondition config) { }

	private void SetupArenaLeague(int leagueId) { }

}

