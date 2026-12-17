using System.Collections.Generic;

namespace BlackDeck;

public interface IBattleCard
{
	IDeckCard DeckCard { get; }

	IBattleCardState State { get; }

	IConfigCard Config { get; }

	string BattleCardIDStr { get; }

	int BattleCardID { get; }

	int SlotID { get; }

	IBattleLogics BattleLogics { get; }

	void CardTransformation(IBattleCardEffect effect, IConfigAbilityTransformation transformationConfig);

	bool IsMatchesTag(string targetTag);

	bool IsMatchesTags(IReadOnlyList<IAbilitiesTargetTags> targetTags);

	bool IsMatchesTags(List<string> where, IReadOnlyList<IAbilitiesTargetTags> targetTags);

	string GetEffectName();
}
