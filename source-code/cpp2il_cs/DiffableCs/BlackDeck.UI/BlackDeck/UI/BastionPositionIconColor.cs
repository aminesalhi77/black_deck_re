namespace BlackDeck.UI;

public class BastionPositionIconColor : BaseElement
{
	internal class GuildWarPositionState
	{
		public GuildWarPosition position; //Field offset: 0x10
		[Nullable(1)]
		public GameObject state; //Field offset: 0x18

		public GuildWarPositionState() { }

	}

	[Nullable(1)]
	[SerializeField]
	private List<GuildWarPositionState> states; //Field offset: 0x30

	public BastionPositionIconColor() { }

	public void Setup(GuildWarPosition position) { }

}

