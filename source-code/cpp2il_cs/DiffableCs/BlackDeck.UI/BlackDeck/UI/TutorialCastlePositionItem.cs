namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TutorialCastlePositionItem : TutorialItem
{
	private string _itemId; //Field offset: 0xA0

	public virtual string Id
	{
		 get { } //Length: 8
	}

	public TutorialCastlePositionItem() { }

	public virtual string get_Id() { }

	public void SetId(string itemId) { }

}

