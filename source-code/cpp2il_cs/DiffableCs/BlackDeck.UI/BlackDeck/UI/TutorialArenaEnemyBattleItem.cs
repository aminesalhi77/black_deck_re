namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TutorialArenaEnemyBattleItem : TutorialItem
{
	[SerializeField]
	private ArenaEnemyBattleElement enemy; //Field offset: 0xA0

	public virtual string Id
	{
		 get { } //Length: 132
	}

	public TutorialArenaEnemyBattleItem() { }

	public virtual string get_Id() { }

}

