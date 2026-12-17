using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigEnemyGods", menuName = "ScriptableObject/Gods/ConfigEnemyGods", order = 103)]
public class ConfigEnemyGods : BaseConfig, IConfigEnemyGods
{
	[SerializeField]
	internal List<StageCardsConfig> enemyCards;

	public IReadOnlyList<IStageCardsConfig> EnemyCards => null;
}
