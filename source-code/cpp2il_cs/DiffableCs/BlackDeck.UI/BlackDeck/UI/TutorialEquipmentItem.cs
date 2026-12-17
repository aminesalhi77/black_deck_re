namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TutorialEquipmentItem : TutorialItem
{
	[SerializeField]
	private SetItemSlot slot; //Field offset: 0xA0

	public virtual string Id
	{
		 get { } //Length: 844
	}

	public TutorialEquipmentItem() { }

	public virtual string get_Id() { }

}

