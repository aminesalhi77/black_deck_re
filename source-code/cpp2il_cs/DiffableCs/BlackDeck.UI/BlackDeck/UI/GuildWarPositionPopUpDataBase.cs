namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public abstract class GuildWarPositionPopUpDataBase : WindowData
{
	public Action onActionTap; //Field offset: 0x10
	public List<GuildWarPosition> Positions; //Field offset: 0x18

	protected GuildWarPositionPopUpDataBase() { }

}

