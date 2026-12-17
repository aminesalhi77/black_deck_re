namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigEnemyGods", menuName = "ScriptableObject/Gods/ConfigEnemyGods", order = 103)]
[Nullable(0)]
[NullableContext(1)]
public class ConfigEnemyGods : BaseConfig, IConfigEnemyGods
{
	[SerializeField]
	internal List<StageCardsConfig> enemyCards; //Field offset: 0x18

	public override IReadOnlyList<IStageCardsConfig> EnemyCards
	{
		 get { } //Length: 8
	}

	public ConfigEnemyGods() { }

	public override IReadOnlyList<IStageCardsConfig> get_EnemyCards() { }

}

