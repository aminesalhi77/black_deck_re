using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class ConfirmNamePopup : BaseWindowWithData<ConfirmNamePopupData>, ITopPanelWindow
{
	[Space]
	[SerializeField]
	private TMP_Text confirmButtonText;

	[SerializeField]
	private TopPanel topPanel;

	[Space]
	[SerializeField]
	private InputPanel nameInputPanel;

	[SerializeField]
	private TMP_Text nameMinCharactersText;

	[SerializeField]
	private GameObject nameCharactersLeftState;

	[SerializeField]
	private GameObject confirmButtonActiveState;

	[SerializeField]
	private GameObject confirmButtonDisabledState;

	private const string CONFIRM_FORMAT = "{0} <sprite name=Gem> {1}";

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void OnBack()
	{
	}

	public void OnCancelClicked()
	{
	}

	public void OnConfirmClicked()
	{
	}

	public void OnSelectionChange(string value)
	{
	}

	private void OnNameInputChanged()
	{
	}

	private char OnGuildNameValidate(string input, int charIndex, char addedChar)
	{
		return '\0';
	}
}
