namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LiveOpsPlayerInfo : PoolElement
{
	[SerializeField]
	[Space]
	private TMP_Text rankText; //Field offset: 0x50
	[SerializeField]
	private TMP_Text nameText; //Field offset: 0x58
	[SerializeField]
	private TMP_Text pointsText; //Field offset: 0x60
	[SerializeField]
	[Space]
	private GameObject bgLightState; //Field offset: 0x68
	[SerializeField]
	private PositionIcon positionIcon; //Field offset: 0x70
	[SerializeField]
	private DownloadImage iconImage; //Field offset: 0x78
	[SerializeField]
	[Space]
	private RectTransform lootPanel; //Field offset: 0x80
	[SerializeField]
	[Space]
	private EffectGradientText goldenNameEffect; //Field offset: 0x88
	private readonly List<LiveOpsLeaderboardLootItem> _selectLoots; //Field offset: 0x90

	public LiveOpsPlayerInfo() { }

	public void EnableLightImage() { }

	public virtual void ResetElement() { }

	public void SetupEntity(ILiveOpsEntity liveOpsEntity, int position, string pointsText) { }

	public void SetupLeaderboard(IConfigLiveOpsLeaderboard leaderboard) { }

	public void SetupLoot(List<IDataModelItem> loots) { }

	public void SetupPosition(int position) { }

}

