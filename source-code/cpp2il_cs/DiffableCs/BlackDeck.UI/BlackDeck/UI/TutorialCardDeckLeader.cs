namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TutorialCardDeckLeader : TutorialItem
{
	[SerializeField]
	private CardUI card; //Field offset: 0xA0

	public virtual string Id
	{
		 get { } //Length: 176
	}

	public TutorialCardDeckLeader() { }

	public virtual string get_Id() { }

}

