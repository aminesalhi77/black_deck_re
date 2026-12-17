namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class AccountLoginWindowData : WindowData
{
	[CompilerGenerated]
	private readonly IReadOnlyList<IAuthProvider> <Providers>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyList<Action> <OnLogin>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Action <OnCancel>k__BackingField; //Field offset: 0x20

	public Action OnCancel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<Action> OnLogin
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IReadOnlyList<IAuthProvider> Providers
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AccountLoginWindowData(IReadOnlyList<IAuthProvider> providers, IReadOnlyList<Action> onLogin, Action onCancel) { }

	[CompilerGenerated]
	public Action get_OnCancel() { }

	[CompilerGenerated]
	public IReadOnlyList<Action> get_OnLogin() { }

	[CompilerGenerated]
	public IReadOnlyList<IAuthProvider> get_Providers() { }

}

