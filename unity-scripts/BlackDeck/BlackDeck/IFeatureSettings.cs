using System;

namespace BlackDeck;

public interface IFeatureSettings : IFeature
{
	int BattleSpeed { get; set; }

	int AutoBattleSpeed { get; set; }

	bool IsBattleAutoplayEnable { get; set; }

	bool DontShowSacrificeCard3Stars { get; set; }

	bool DontShowSacrificeCardWithEquipments { get; set; }

	bool DontShowPossibleUseCardInFuse { get; set; }

	bool DontShowSacrificeCardWithFoil { get; set; }

	bool IsUsingFastSacrificeRareCards { get; set; }

	bool IsUsingFastSacrificeEpicCards { get; set; }

	bool IsPriorityFastSacrificeBrews { get; set; }

	bool DontShowSacrificeCardTrait { get; set; }

	bool DontShowSacrificeCardSkins { get; set; }

	int EquipmentUpgradeOption { get; set; }

	event Action OnFastSacrificeSettingsChanged;
}
