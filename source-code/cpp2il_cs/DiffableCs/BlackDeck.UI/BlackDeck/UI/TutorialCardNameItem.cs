namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TutorialCardNameItem : TutorialItem
{
	[SerializeField]
	[Space]
	protected MonoBehaviour battleCardUI; //Field offset: 0xA0

	public virtual string Id
	{
		 get { } //Length: 5004
	}

	public TutorialCardNameItem() { }

	public virtual string get_Id() { }

}

