namespace BlackDeck;

public interface IDataModelSettings
{
	bool DontShowSacrificeCard3Stars { get; }

	bool DontShowSacrificeCardWithEquipments { get; }

	bool DontShowPossibleUseCardInFuse { get; }

	bool DontShowSacrificeCardWithFoil { get; }

	bool IsUsingFastSacrificeRareCards { get; }

	bool IsUsingFastSacrificeEpicCards { get; }

	bool IsPriorityFastSacrificeBrews { get; }

	bool DontShowSacrificeCardTrait { get; }

	bool DontShowSacrificeCardSkins { get; }

	int EquipmentUpgradeOption { get; }
}
