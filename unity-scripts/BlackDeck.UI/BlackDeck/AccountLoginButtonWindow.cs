using BlackDeck.UI;

namespace BlackDeck;

public class AccountLoginButtonWindow : BaseWindowWithData<AccountLoginButtonWindowData>
{
	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	protected override void OnOpen()
	{
	}

	public override void SetOrderCanvases(int order)
	{
	}

	public void OnButtonClickLogin()
	{
	}

	protected override void AfterClose()
	{
	}
}
