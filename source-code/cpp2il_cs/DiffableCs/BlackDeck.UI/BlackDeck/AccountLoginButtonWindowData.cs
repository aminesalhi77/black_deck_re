namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class AccountLoginButtonWindowData : WindowData
{
	public readonly Action OnLogin; //Field offset: 0x10

	public AccountLoginButtonWindowData(Action onLogin) { }

}

