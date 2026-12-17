namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TutorialCardItem : TutorialItem
{
	[SerializeField]
	[Space]
	protected MonoBehaviour battleCardUI; //Field offset: 0xA0

	public virtual string Id
	{
		 get { } //Length: 3188
	}

	public TutorialCardItem() { }

	public virtual string get_Id() { }

}

