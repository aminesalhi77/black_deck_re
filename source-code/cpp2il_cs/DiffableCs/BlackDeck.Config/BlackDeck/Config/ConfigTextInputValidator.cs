namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "TextInputValidator", menuName = "ScriptableObject/TextInputValidator", order = 50)]
[Nullable(0)]
[NullableContext(1)]
public class ConfigTextInputValidator : BaseConfig, IConfigTextInputValidator
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public TextInputType inputType; //Field offset: 0x10

		public <>c__DisplayClass6_0() { }

		[NullableContext(0)]
		internal bool <IsValidCharacter>b__0(TextInputValidatorData d) { }

	}

	private const string STRING_CHECK_PATTERN = "\s+"; //Field offset: 0x0
	[SerializeField]
	private TextInputValidatorData[] validatorDatas; //Field offset: 0x18
	[SerializeField]
	[Space]
	private string domainPattern; //Field offset: 0x20

	public ConfigTextInputValidator() { }

	public override bool IsInputContainDomain(string checkedInput) { }

	private bool IsValidAsianCharacter(char c) { }

	private bool IsValidCharacter(char c, TextInputType inputType, IFontAsset fontAsset) { }

	public override char ValidateInputChar(char checkedChar, TextInputType inputType, IFontAsset fontAsset) { }

	public override string ValidateInputString(string checkedInput) { }

}

