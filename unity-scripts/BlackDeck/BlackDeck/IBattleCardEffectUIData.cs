using UnityEngine;

namespace BlackDeck;

public interface IBattleCardEffectUIData
{
	IBattleCardEffect BattleCardEffect { get; }

	ConfigEnums.AbilityType SuppressedType { get; }

	IConfigSetEquipment ConfigSetEquipment { get; }

	int CurrentDuration { get; }

	int Duration { get; }

	Color Color { get; }

	ConfigEnums.AbilityEffectQualityType EffectQuality { get; }

	bool IsFoilEffect { get; }

	string GetEffectIcon();

	bool IsShowCard();

	bool IsSquare();

	string GetCardIconName();

	string GetLabel();
}
