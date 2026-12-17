namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BoostLootMiniGame : BaseLootMiniGame
{
	private const float SHOW_DURATION = 0.4; //Field offset: 0x0
	[Header("Boost")]
	[SerializeField]
	private TextMeshProUGUI _factorText; //Field offset: 0xE0

	public BoostLootMiniGame() { }

	public Tween GetShowTween(Vector3 startPosition) { }

	private void SetBoostText(IConfigLootFactorMiniGame lootFactor) { }

	protected virtual void SetupConfig() { }

}

