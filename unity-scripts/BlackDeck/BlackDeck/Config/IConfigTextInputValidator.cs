namespace BlackDeck.Config;

public interface IConfigTextInputValidator
{
	string ValidateInputString(string checkedInput);

	bool IsInputContainDomain(string checkedInput);

	char ValidateInputChar(char checkedChar, TextInputType inputType, IFontAsset fontAsset);
}
