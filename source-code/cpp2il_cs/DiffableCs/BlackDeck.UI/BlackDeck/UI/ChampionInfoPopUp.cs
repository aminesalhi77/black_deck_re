namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ChampionInfoPopUp : PlayerInfoPopUp, IGuildWindow
{
	[SerializeField]
	protected PositionPanel positionPanel; //Field offset: 0x1B0
	[SerializeField]
	protected GameObject attackState; //Field offset: 0x1B8
	[SerializeField]
	protected GameObject defendState; //Field offset: 0x1C0
	[SerializeField]
	private GameObject positionState; //Field offset: 0x1C8
	[SerializeField]
	private RectTransform decksRect; //Field offset: 0x1D0
	[SerializeField]
	private RectTransform decksBlockRect; //Field offset: 0x1D8
	[SerializeField]
	private float decksHeight; //Field offset: 0x1E0
	[SerializeField]
	private float decksPositionHeight; //Field offset: 0x1E4
	[SerializeField]
	private float decksBlockTop; //Field offset: 0x1E8
	[SerializeField]
	private float decksBlockPositionTop; //Field offset: 0x1EC

	public ChampionInfoPopUp() { }

	private void OnSelectedDeckChanged(int deckIndex) { }

	protected virtual void ResetWindow() { }

	public virtual void Setup(IDataModelArenaPlayer enemyPlayer, NetworkGuildInfo guildInfo, bool attackDeck = false, bool isPlayerInfoUpdated = true, NetworkGuildWarChampion champion = null, int deckIndex = -1, bool forceSelectButtonsState = false, IDataModelArenaLog log = null) { }

	public void UpdateInfo(IDataModelArenaPlayer enemyPlayer, NetworkGuildInfo guildInfo) { }

}

