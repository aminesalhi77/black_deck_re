namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BastionPositionIcon : BaseElement
{
	[SerializeField]
	private BastionPositionIconColor blue; //Field offset: 0x30
	[SerializeField]
	private BastionPositionIconColor red; //Field offset: 0x38
	[SerializeField]
	private GameObject blueState; //Field offset: 0x40
	[SerializeField]
	private GameObject redState; //Field offset: 0x48

	public BastionPositionIcon() { }

	public void Setup(GuildWarPosition position, bool isAttack) { }

}

