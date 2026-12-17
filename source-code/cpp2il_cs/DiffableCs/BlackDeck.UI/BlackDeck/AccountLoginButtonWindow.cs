namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
public class AccountLoginButtonWindow : BaseWindowWithData<AccountLoginButtonWindowData>
{

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public AccountLoginButtonWindow() { }

	protected virtual void AfterClose() { }

	public virtual WindowType get_WindowType() { }

	public void OnButtonClickLogin() { }

	protected virtual void OnOpen() { }

	public virtual void SetOrderCanvases(int order) { }

}

