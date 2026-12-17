namespace BlackDeck;

[NullableContext(1)]
public interface IBattleWindowFields
{

	public IReadOnlyList<IRectTransformArray> AlliesCardsPosition
	{
		 get { } //Length: 0
	}

	public RectTransform AllyAltarRect
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IRectTransformArray> EnemiesCardsPosition
	{
		 get { } //Length: 0
	}

	public RectTransform EnemyAltarRect
	{
		 get { } //Length: 0
	}

	public GameObject EnemyDeck
	{
		 get { } //Length: 0
	}

	public RectTransform GuildBossRect
	{
		 get { } //Length: 0
	}

	public GameObject TowerBarObject
	{
		 get { } //Length: 0
	}

	public ITowerBattleBarUI TowerBarUI
	{
		 get { } //Length: 0
	}

	public ITowerBattleCheckpointUI TowerBattleCheckpointUI
	{
		 get { } //Length: 0
	}

	public RectTransform DeckPosition(BattleTeamType teamType) { }

	public IReadOnlyList<IRectTransformArray> get_AlliesCardsPosition() { }

	public RectTransform get_AllyAltarRect() { }

	public IReadOnlyList<IRectTransformArray> get_EnemiesCardsPosition() { }

	public RectTransform get_EnemyAltarRect() { }

	public GameObject get_EnemyDeck() { }

	public RectTransform get_GuildBossRect() { }

	public GameObject get_TowerBarObject() { }

	public ITowerBattleBarUI get_TowerBarUI() { }

	public ITowerBattleCheckpointUI get_TowerBattleCheckpointUI() { }

	public void HideRedealButton() { }

	public void ResetLuckAnimation() { }

	public void SetAllyAltarHp(int value, int maxValue) { }

	public void SetAutoplayButton(bool state) { }

	public void SetBarText(string text) { }

	public void SetBattleSpeedText(int speed) { }

	public void SetEnemyAltarHp(int value, int maxValue) { }

	public void SetStateLeaveButtonCanvas(bool state) { }

	public void SetStateMainButtons(bool state) { }

	public UniTask ShowLuckAnimation(BattleTeamType teamType, CancellationToken token) { }

	public void StartZoomAnimation() { }

	public RectTransform TransformCard(BattleTeamType teamType) { }

	public void UpdateAllyAltarHp(int value, int maxValue) { }

	public void UpdateEnemyAltarHp(int value, int maxValue) { }

	public void UpdateGuildBossProgressChests(IConfigGuildBossReward rewardConfig, long score) { }

}

