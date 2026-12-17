namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LiveOpsLeaderboardPanel : BaseElement
{
	private const string LocalizeKey = "Windows.Event.Leaderboard.Place"; //Field offset: 0x0
	private const string PointsFormat = "<sprite name={0}> {1}"; //Field offset: 0x0
	[SerializeField]
	private Transform contentTransform; //Field offset: 0x30
	[Header("Player Info")]
	[SerializeField]
	[Space]
	private DownloadImage playerIconImage; //Field offset: 0x38
	[SerializeField]
	private TMP_Text playerRankText; //Field offset: 0x40
	[SerializeField]
	private TMP_Text playerNameText; //Field offset: 0x48
	[SerializeField]
	private TMP_Text playerLiveOpsPointsText; //Field offset: 0x50
	[SerializeField]
	private TMP_Text playerPositionText; //Field offset: 0x58
	[SerializeField]
	private EffectGradientText goldenNameEffect; //Field offset: 0x60
	private List<LiveOpsPlayerInfo> _liveOpsPlayerInfos; //Field offset: 0x68

	public LiveOpsLeaderboardPanel() { }

	public virtual void ResetElement() { }

	public void Setup(IConfigLiveOpsEvent eventConfig, IReadOnlyList<ILiveOpsEntity> leaderboard, IFeatureLiveOps featureLiveOps) { }

	public void SetupPlayerInfo(ILiveOpsEntity player, int position, string liveOpsPointsIconId) { }

}

