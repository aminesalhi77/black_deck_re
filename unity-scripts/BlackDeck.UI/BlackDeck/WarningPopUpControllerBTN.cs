using System;

namespace BlackDeck;

public class WarningPopUpControllerBTN
{
	public string BtnText { get; }

	public bool BtnLocalize { get; }

	public Action BtnAction { get; }

	public WarningPopUp.ButtonColor BtnColor { get; }

	public float PreferredWidth { get; }

	public WarningPopUpControllerBTN(WarningPopUp.ButtonColor btnColor, string btnText, bool btnLocalize, Action btnAction, float preferredWidth = 0f)
	{
	}
}
