namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TutorialSetItem : TutorialItem
{
	[SerializeField]
	[Space]
	private SetTitle setTitle; //Field offset: 0xA0

	public virtual string Id
	{
		 get { } //Length: 348
	}

	public TutorialSetItem() { }

	public virtual string get_Id() { }

}

