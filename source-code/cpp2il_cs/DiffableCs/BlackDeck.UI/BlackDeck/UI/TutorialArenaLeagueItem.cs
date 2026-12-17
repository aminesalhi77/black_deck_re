namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TutorialArenaLeagueItem : TutorialItem
{
	[SerializeField]
	private ArenaLeagueElement league; //Field offset: 0xA0

	public virtual string Id
	{
		 get { } //Length: 132
	}

	public TutorialArenaLeagueItem() { }

	public virtual string get_Id() { }

}

