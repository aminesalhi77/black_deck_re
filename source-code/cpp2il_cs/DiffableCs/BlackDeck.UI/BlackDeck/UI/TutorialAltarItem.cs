namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TutorialAltarItem : TutorialItem
{
	private string _id; //Field offset: 0xA0

	public virtual string Id
	{
		 get { } //Length: 8
	}

	public TutorialAltarItem() { }

	public virtual string get_Id() { }

	public void SetIsAlly(bool isAlly) { }

}

