namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class AccountUserPanelData
{
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"provider", "context"})]
	public readonly ValueTuple<IAuthProvider, NetworkContext> Data; //Field offset: 0x10
	[CompilerGenerated]
	private Action <OnButtonClick>k__BackingField; //Field offset: 0x20

	public Action OnButtonClick
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public AccountUserPanelData(ValueTuple<IAuthProvider, NetworkContext> data) { }

	[CompilerGenerated]
	public Action get_OnButtonClick() { }

	[CompilerGenerated]
	public void set_OnButtonClick(Action value) { }

}

