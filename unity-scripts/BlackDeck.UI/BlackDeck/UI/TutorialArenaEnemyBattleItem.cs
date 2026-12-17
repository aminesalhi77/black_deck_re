using UnityEngine;

namespace BlackDeck.UI;

public class TutorialArenaEnemyBattleItem : TutorialItem
{
	[SerializeField]
	private ArenaEnemyBattleElement enemy;

	public override string Id => null;
}
