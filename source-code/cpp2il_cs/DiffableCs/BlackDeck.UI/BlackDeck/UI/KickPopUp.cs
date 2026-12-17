namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class KickPopUp : DemotePopUp
{
	[SerializeField]
	private Toggle clearMessagesToggle; //Field offset: 0x140
	[SerializeField]
	private GameObject championState; //Field offset: 0x148

	public KickPopUp() { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <OnOpen>b__2_0(NetworkGuildWarChampion c) { }

	public void OnClearMessagesClick() { }

	protected virtual void OnOpen() { }

}

