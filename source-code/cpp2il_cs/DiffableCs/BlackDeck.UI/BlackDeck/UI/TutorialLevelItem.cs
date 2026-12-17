namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TutorialLevelItem : TutorialItem
{
	[SerializeField]
	private StagePanelCampaign stage; //Field offset: 0xA0

	public virtual string Id
	{
		 get { } //Length: 132
	}

	public TutorialLevelItem() { }

	public virtual string get_Id() { }

}

