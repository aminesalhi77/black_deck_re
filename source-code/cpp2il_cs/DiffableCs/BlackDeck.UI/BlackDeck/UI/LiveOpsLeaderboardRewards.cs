namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LiveOpsLeaderboardRewards : BaseElement
{
	[SerializeField]
	private TMP_Text tournamentRules; //Field offset: 0x30
	[SerializeField]
	private Transform tournamentRulesRoot; //Field offset: 0x38
	private readonly List<LiveOpsPlayerInfo> _tournamentRewards; //Field offset: 0x40

	public LiveOpsLeaderboardRewards() { }

	public virtual void ResetElement() { }

	public void Setup(string tournamentRulesText, IConfigLiveOpsEvent tournamentConfig) { }

}

