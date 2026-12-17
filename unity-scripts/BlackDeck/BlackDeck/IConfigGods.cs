using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigGods
{
	IReadOnlyList<IConfigEnemyGods> EnemyGods { get; }

	IReadOnlyList<IFragmentSummonCardConfig> Fragments { get; }

	IConfigAbilityBase OutAbility { get; }

	bool IsTestFight { get; }

	bool IsPreviewInfoButton { get; }
}
