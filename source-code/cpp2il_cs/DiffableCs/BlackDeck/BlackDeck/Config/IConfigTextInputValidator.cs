namespace BlackDeck.Config;

[NullableContext(1)]
public interface IConfigTextInputValidator
{

	public bool IsInputContainDomain(string checkedInput) { }

	public char ValidateInputChar(char checkedChar, TextInputType inputType, IFontAsset fontAsset) { }

	public string ValidateInputString(string checkedInput) { }

}

