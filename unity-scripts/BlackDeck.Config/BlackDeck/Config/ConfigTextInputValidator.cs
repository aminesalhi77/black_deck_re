using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "TextInputValidator", menuName = "ScriptableObject/TextInputValidator", order = 50)]
public class ConfigTextInputValidator : BaseConfig, IConfigTextInputValidator
{
	[SerializeField]
	private TextInputValidatorData[] validatorDatas;

	[SerializeField]
	[Space]
	private string domainPattern;

	private const string STRING_CHECK_PATTERN = "\\s+";

	public string ValidateInputString(string checkedInput)
	{
		return null;
	}

	public bool IsInputContainDomain(string checkedInput)
	{
		return false;
	}

	public char ValidateInputChar(char checkedChar, TextInputType inputType, IFontAsset fontAsset)
	{
		return '\0';
	}

	private bool IsValidCharacter(char c, TextInputType inputType, IFontAsset fontAsset)
	{
		return false;
	}

	private bool IsValidAsianCharacter(char c)
	{
		return false;
	}
}
