namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ConfirmGuildNameWindowData : WindowData
{
	public string Name; //Field offset: 0x10
	public NetworkGuildInfo GuildInfo; //Field offset: 0x18
	public Action<String> OnNameChanged; //Field offset: 0x20

	public ConfirmGuildNameWindowData() { }

}

