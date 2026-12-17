namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class TutorialDungeonHubPanelItem : TutorialItem
{
	private bool _active; //Field offset: 0xA0

	public virtual string Id
	{
		 get { } //Length: 136
	}

	public TutorialDungeonHubPanelItem() { }

	public virtual string get_Id() { }

	public void SetActive(bool active) { }

}

