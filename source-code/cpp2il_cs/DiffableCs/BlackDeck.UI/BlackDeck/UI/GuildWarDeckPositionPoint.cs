namespace BlackDeck.UI;

public class GuildWarDeckPositionPoint : BaseElement
{
	[Nullable(1)]
	[SerializeField]
	private GameObject activeState; //Field offset: 0x30

	public bool SetActiveState
	{
		 set { } //Length: 32
	}

	public bool SetVisible
	{
		 set { } //Length: 40
	}

	public GuildWarDeckPositionPoint() { }

	public void set_SetActiveState(bool value) { }

	public void set_SetVisible(bool value) { }

}

