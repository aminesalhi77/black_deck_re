namespace BlackDeck;

public class ConfirmPurchasePopUpBTN
{
	public ConfirmPurchasePopUp.ButtonColor BtnColor { get; }

	public ConfirmPurchasePopUp.Сurrency Сurrency { get; }

	public string BtnText { get; }

	public ConfirmPurchasePopUp.Message BtnAction { get; }

	public bool IsLockButton { get; }

	public ConfirmPurchasePopUpBTN(ConfirmPurchasePopUp.ButtonColor btnColor, ConfirmPurchasePopUp.Сurrency currency, string btnText, ConfirmPurchasePopUp.Message btnAction, bool isLockButton = false)
	{
	}
}
