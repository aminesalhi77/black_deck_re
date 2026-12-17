using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigGods", menuName = "ScriptableObject/Gods/ConfigGods", order = 103)]
public class ConfigGods : BaseConfig, IConfigGods
{
	[SerializeField]
	internal List<ConfigEnemyGods> enemyGods;

	[SerializeField]
	internal List<FragmentSummonCardConfig> fragments;

	[SerializeField]
	internal BaseConfig outAbility;

	[SerializeField]
	internal bool isTestFight;

	[SerializeField]
	internal bool isPreviewInfoButton;

	public IReadOnlyList<IConfigEnemyGods> EnemyGods => null;

	public IReadOnlyList<IFragmentSummonCardConfig> Fragments => null;

	public IConfigAbilityBase OutAbility => null;

	public bool IsTestFight => false;

	public bool IsPreviewInfoButton => false;
}
