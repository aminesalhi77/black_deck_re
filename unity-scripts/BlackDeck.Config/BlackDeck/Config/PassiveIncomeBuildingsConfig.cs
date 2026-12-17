using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "PassiveIncomeBuildingsConfig", menuName = "ScriptableObject/PassiveIncomeBuildings/PassiveIncomeBuildingsConfig", order = 102)]
public class PassiveIncomeBuildingsConfig : BaseConfig, IAutoConfigurable, IPassiveIncomeBuildingsConfig
{
	[SerializeField]
	internal List<PassiveIncomeBuilding> passiveIncomeBuildings;

	[SerializeField]
	internal List<GemMineLevel> gemMineLevels;

	[SerializeField]
	internal List<SparringPitLevel> sparringPitLevels;

	[Space]
	[SerializeField]
	private bool isGemMineDisabled;

	IReadOnlyList<IPassiveIncomeBuilding> IPassiveIncomeBuildingsConfig.PassiveIncomeBuildings => null;

	IReadOnlyList<IGemMineLevel> IPassiveIncomeBuildingsConfig.GemMineLevels => null;

	IReadOnlyList<ISparringPitLevel> IPassiveIncomeBuildingsConfig.SparringPitLevels => null;

	public bool IsGemMineDisabled => false;

	public void UpdateConfig(bool strict)
	{
	}
}
